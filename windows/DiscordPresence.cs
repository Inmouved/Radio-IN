using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RadioIN;

// One local connection per listening session. All IPC runs off the WPF thread.
sealed class DiscordPresence : IDisposable
{
    internal const string ApplicationId = "1588215345162883105";
    const string Logo = "https://raw.githubusercontent.com/Inmouved/Radio-IN/main/windows/assets/app.png";
    static readonly int pid = Process.GetCurrentProcess().Id;
    readonly CancellationTokenSource lifetime = new();
    readonly string pipePrefix;
    internal volatile string Status = "Connexion à Discord…";
    volatile string activity = "";
    readonly object sync = new();
    NamedPipeClientStream? current;

    internal DiscordPresence(string prefix = "discord-ipc-")
    {
        pipePrefix = prefix;
        _ = Task.Run(Run);
    }

    static string ShortText(string value)
    {
        value = value.Trim();
        if (value.Length <= 100) return value;
        return value.Substring(0, char.IsHighSurrogate(value[98]) ? 98 : 99) + "…";
    }

    internal static string Activity(string title, string artist, string artwork, long start, string album = "")
    {
        string details = ShortText(title);
        bool track = details.Length != 0;
        string caption = ShortText(album);
        if (caption.Length == 0 || caption.Equals(details, StringComparison.OrdinalIgnoreCase))
            caption = "🔴 En direct sur Radio IN";
        bool cover = track && Uri.TryCreate(artwork, UriKind.Absolute, out var uri)
            && uri.Scheme == "https" && uri.Host == "radio-in.duckdns.org" && uri.Port == 443
            && uri.UserInfo.Length == 0 && artwork.Length <= 256;
        var buttons = new List<object> { new { label = "Écouter Radio IN", url = "https://radio-in.duckdns.org/public/radio_in" } };
        var data = new Dictionary<string,object> {
            ["type"] = 2,
            ["status_display_type"] = track ? 2 : 0,
            ["details"] = track ? details : "Radio IN",
            ["state"] = track && artist.Length > 0 ? ShortText(artist) : "En direct",
            ["assets"] = cover ? new { large_image = artwork, large_text = caption, small_image = Logo, small_text = "Radio IN" }
                : (object)new { large_image = Logo, large_text = track ? caption : "Radio IN" },
            ["buttons"] = buttons
        };
        if (track && start > 0 && start <= DateTimeOffset.UtcNow.ToUnixTimeSeconds()) data["timestamps"] = new { start };
        return new JavaScriptSerializer().Serialize(data);
    }

    internal void Update(string json) => activity = json;

    static async Task Send(Stream pipe, int op, string message)
    {
        byte[] body = Encoding.UTF8.GetBytes(message);
        byte[] frame = new byte[8 + body.Length];
        BitConverter.GetBytes(op).CopyTo(frame, 0);
        BitConverter.GetBytes(body.Length).CopyTo(frame, 4);
        body.CopyTo(frame, 8);
        await pipe.WriteAsync(frame, 0, frame.Length);
    }

    static async Task<byte[]> ReadBytes(Stream pipe, int length)
    {
        if (length < 0 || length > 1024 * 1024) throw new InvalidDataException();
        var buffer = new byte[length];
        int offset = 0;
        while (offset < length) {
            int read = await pipe.ReadAsync(buffer, offset, length - offset);
            if (read == 0) throw new EndOfStreamException();
            offset += read;
        }
        return buffer;
    }

    internal static async Task<(int Op, string Body)> ReadFrame(Stream pipe)
    {
        var header = await ReadBytes(pipe, 8);
        var body = await ReadBytes(pipe, BitConverter.ToInt32(header, 4));
        return (BitConverter.ToInt32(header, 0), Encoding.UTF8.GetString(body));
    }

    async Task Communicate(Stream pipe, CancellationToken token)
    {
        var serializer = new JavaScriptSerializer();
        await Send(pipe, 0, serializer.Serialize(new { v = 1, client_id = ApplicationId }));
        var read = ReadFrame(pipe);
        var deadline = DateTime.UtcNow.AddSeconds(8);
        bool ready = false;
        string sent = "", pending = "";
        while (!token.IsCancellationRequested) {
            await Task.WhenAny(read, Task.Delay(350, token));
            token.ThrowIfCancellationRequested();
            if (read.IsCompleted) {
                var frame = await read;
                if (frame.Op == 2) throw new IOException();
                if (frame.Op == 3) await Send(pipe, 4, frame.Body);
                else if (frame.Op == 1) {
                    using var doc = System.Text.Json.JsonDocument.Parse(frame.Body);
                    var root = doc.RootElement;
                    string evt = root.TryGetProperty("evt", out var name) ? name.ToString() : "";
                    if (evt == "ERROR") throw new InvalidDataException();
                    if (evt == "READY") { ready = true; Status = "Discord connecté."; }
                    if (pending.Length != 0 && root.TryGetProperty("nonce", out var nonce) && nonce.ToString() == pending) {
                        pending = "";
                        Status = "Activité transmise à Discord.";
                    }
                }
                read = ReadFrame(pipe);
            }
            if ((!ready || pending.Length != 0) && DateTime.UtcNow > deadline) throw new TimeoutException();
            var latest = activity;
            if (!ready || pending.Length != 0 || latest.Length == 0 || sent == latest) continue;
            pending = Guid.NewGuid().ToString("N");
            var command = new { cmd = "SET_ACTIVITY", args = new { pid, activity = serializer.DeserializeObject(latest) }, nonce = pending };
            await Send(pipe, 1, serializer.Serialize(command));
            deadline = DateTime.UtcNow.AddSeconds(8);
            sent = latest;
        }
    }

    async Task Run()
    {
        var token = lifetime.Token;
        try {
            while (!token.IsCancellationRequested) {
                Status = "Recherche de Discord sur ce PC…";
                for (int index = 0; index < 10; index++) {
                    token.ThrowIfCancellationRequested();
                    using var pipe = new NamedPipeClientStream(".", pipePrefix + index, PipeDirection.InOut,
                        PipeOptions.Asynchronous, System.Security.Principal.TokenImpersonationLevel.Identification);
                    try { pipe.Connect(100); }
                    catch (TimeoutException) { continue; }
                    catch (IOException) { continue; }
                    lock (sync) {
                        if (token.IsCancellationRequested) return;
                        current = pipe;
                    }
                    try { await Communicate(pipe, token); }
                    catch (InvalidDataException) { Status = "Activité refusée. Vérifiez l’identifiant Discord."; }
                    catch (Exception) when (!token.IsCancellationRequested) { Status = "Discord déconnecté. Nouvel essai automatique."; }
                    finally { lock (sync) current = null; }
                    break;
                }
                if (Status.StartsWith("Recherche")) Status = "Discord indisponible. Nouvel essai automatique.";
                await Task.Delay(10000, token);
            }
        } catch (Exception) when (token.IsCancellationRequested) { }
        catch (Exception ex) { Status = "Connexion Discord indisponible."; LocalLog.Write("Discord", ex); }
        finally { lifetime.Dispose(); }
    }

    public void Dispose()
    {
        lock (sync) {
            try { lifetime.Cancel(); } catch (ObjectDisposedException) { }
            // Disconnecting the dedicated RPC pipe removes its presence, including on exit.
            current?.Dispose();
            current = null;
        }
    }
}

public partial class MainWindow
{
    DiscordPresence? discord;
    TextBlock? discordStatus;
    void UpdateDiscord(bool listening)
    {
        int mode = preferences.DiscordMode;
        bool share = !testMode && mode is 1 or 2 && listening;
        if (discord != null && !share) {
            discord.Dispose();
            discord = null;
        }
        if (share) {
            discord ??= new DiscordPresence();
            discord.Update(mode == 2 && CurrentTrackAvailable
                ? DiscordPresence.Activity(SongTitle.Text, Artist.Text, artUrl, currentPlayedAt, currentAlbum)
                : DiscordPresence.Activity("", "", "", 0));
        }
        if (discordStatus != null) discordStatus.Text = mode == 0 ? "Partage désactivé." :
            discord?.Status ?? "En attente de la lecture.";
    }

    void AddDiscordSettings(StackPanel panel)
    {
        panel.Children.Add(new TextBlock { Text = "Activité visible sur votre profil Discord pendant l’écoute", Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap });
        var modes = new ComboBox {
            ItemsSource = new[] { "Désactivée", "RADIO IN uniquement", "RADIO IN, titre, artiste et pochette" },
            SelectedIndex = preferences.DiscordMode is 1 or 2 ? preferences.DiscordMode : 0, Margin = new Thickness(0,8,0,10)
        };
        System.Windows.Automation.AutomationProperties.SetName(modes, "Partage Discord");
        modes.SelectionChanged += (_, _) => { preferences.DiscordMode = modes.SelectedIndex; SavePreferences(); RefreshLiveFeatures(); };
        panel.Children.Add(modes);
        panel.Children.Add(new TextBlock {
            Text = "Ouvrez Discord sur ce PC et autorisez le partage d’activité dans ses paramètres. L’activité disparaît lorsque vous arrêtez la lecture.",
            Foreground = Brushes.LightSteelBlue, TextWrapping = TextWrapping.Wrap
        });
        discordStatus = new TextBlock { Foreground = Brushes.LightSteelBlue, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,10,0,0) };
        panel.Children.Add(discordStatus);
        UpdateDiscord(playing && !retryAt.HasValue && audio?.State == 3);
    }
}
