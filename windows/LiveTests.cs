using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows;
using Windows.Media;

namespace RadioIN;
public partial class MainWindow
{
    async Task TestLiveFeatures()
    {
        var report = new List<string>();
        var path = Path.Combine(AppContext.BaseDirectory, "live-features-test.txt");
        void Check(bool success, string label)
        {
            if (!success) throw new InvalidOperationException(label);
            report.Add("PASS: " + label);
            File.WriteAllLines(path, report);
        }
        try {
            timer.Stop();
            audioTimer.Stop();
            while (refreshing) await Task.Delay(50);
            Check(preferences.DiscordMode == 0, "Discord désactivé par défaut");
            if (Environment.GetCommandLineArgs().Contains("--discord-handshake-test")) {
                using var realDiscord = new DiscordPresence();
                var deadline = DateTime.UtcNow.AddSeconds(12);
                while (realDiscord.Status != "Discord connecté." && DateTime.UtcNow < deadline) await Task.Delay(100);
                Check(realDiscord.Status == "Discord connecté.", "Discord local accepte l’identifiant de RADIO IN sans partage de statut. " + realDiscord.Status);
            }
            string prefix = "radio-in-local-test-" + Guid.NewGuid().ToString("N") + "-";
            using (var server = new NamedPipeServerStream(prefix + "0", PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
            using (var rpc = new DiscordPresence(prefix)) {
                async Task Reply(int op, string json) {
                    var bytes = Encoding.UTF8.GetBytes(json);
                    var frame = BitConverter.GetBytes(op).Concat(BitConverter.GetBytes(bytes.Length)).Concat(bytes).ToArray();
                    await server.WriteAsync(frame, 0, frame.Length);
                }
                var connection = server.WaitForConnectionAsync();
                Check(await Task.WhenAny(connection, Task.Delay(4000)) == connection, "Connexion IPC locale simulée");
                var hello = await DiscordPresence.ReadFrame(server);
                Check(hello.Op == 0 && hello.Body.Contains(DiscordPresence.ApplicationId), "Envoi de l’identifiant public");
                await Reply(1, "{\"evt\":\"READY\"}");
                const string art = "https://radio-in.duckdns.org/art.jpg";
                rpc.Update(DiscordPresence.Activity("Titre privé", "Artiste", art, 1234, "Album test"));
                var detail = await DiscordPresence.ReadFrame(server);
                var data = new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(detail.Body);
                Check(detail.Op == 1 && detail.Body.Contains("Titre privé") && detail.Body.Contains("art.jpg") &&
                    detail.Body.Contains("\"type\":2") && detail.Body.Contains("Écouter Radio IN"), "Titre et pochette en mode Écoute");
                using var payload = System.Text.Json.JsonDocument.Parse(detail.Body);
                var presence = payload.RootElement.GetProperty("args").GetProperty("activity");
                Check(S(presence, "details") == "Titre privé" && S(presence, "state") == "Artiste" &&
                    S(presence.GetProperty("assets"), "large_text") == "Album test", "Discord : titre, artiste et album distincts");
                string Caption(string album, string image) {
                    using var document = System.Text.Json.JsonDocument.Parse(DiscordPresence.Activity("Psycho Diva", "BORN", image, 1234, album));
                    return S(document.RootElement.GetProperty("assets"), "large_text");
                }
                Check(Caption("  PSYCHO DIVA ", art) == "🔴 En direct sur Radio IN", "Discord : album identique au titre");
                Check(Caption("", art) == "🔴 En direct sur Radio IN", "Discord : album absent");
                Check(Caption("Album test", "") == "Album test", "Discord : album sans pochette");
                await Reply(1, new JavaScriptSerializer().Serialize(new { nonce = data["nonce"], evt = (string?)null }));
                rpc.Update(DiscordPresence.Activity("", "", "", 0));
                var minimal = await DiscordPresence.ReadFrame(server);
                Check(!minimal.Body.Contains("Titre privé") && !minimal.Body.Contains("Album test") && !minimal.Body.Contains("art.jpg") && !minimal.Body.Contains("timestamps"), "Mode radio seul sans détails du morceau");
                await Reply(3, "{}");
                Check((await DiscordPresence.ReadFrame(server)).Op == 4, "Réponse au ping Discord");
                rpc.Dispose();
                Check(await server.ReadAsync(new byte[1], 0, 1) == 0, "Fin de la connexion à l’arrêt");
            }
            Check(SearchLink("https://open.spotify.com/search/", "A & B", "Test/#").EndsWith("A%20%26%20B%20Test%2F%23"), "Recherche avec accents et caractères spéciaux");
            metadataOnline = true;
            currentSongId = "test";
            SongTitle.Text = "Écho"; Artist.Text = "A & B";
            using (var doc = System.Text.Json.JsonDocument.Parse("{\"duration\":185,\"elapsed\":65}"))
                ReadTrackTiming(doc.RootElement);
            var row = new UpcomingTrack { Title = "ÉCHO", Artist = "A & B", ExpectedUtc = DateTime.UtcNow.AddMinutes(2) };
            upcoming = new UpcomingSnapshot { UpdatedUtc = DateTime.UtcNow, Tracks = new List<UpcomingTrack> { row } };
            ChangeMode(0);
            Check(ElapsedLabel.Text == "1:05" && RemainingLabel.Text == "−2:00" && NextRow.IsVisible, "Progression et prochain morceau en Compact");
            ChangeMode(1); Check(!LiveInfo.IsVisible, "Réduit préservé");
            ChangeMode(3); Check(!LiveInfo.IsVisible, "Pochette préservée");
            ChangeMode(2); Check(LiveInfo.IsVisible, "Progression en Large");
            ChangeMode(0);
            preferences.Favorites.Add(new Favorite { Id = "test", Title = "echo", Artist = "A & B" });
            preferences.FavoriteAlerts = true;
            AlertUpcomingFavorites();
            Check(NoticeText.Text.Contains("ÉCHO"), "Alerte favori sans distinction d’accent");
            NoticeText.Text = "";
            row.ExpectedUtc = DateTime.UtcNow.AddMinutes(3);
            AlertUpcomingFavorites();
            Check(NoticeText.Text == "", "Aucune répétition lors du décalage d’horaire");
            upcoming.Stale = true;
            durationSeconds = 0;
            RenderLiveInfo();
            Check(!LiveInfo.IsVisible, "File périmée et durée inconnue masquées");
            preferences.WindowsControls = true;
            playing = true;
            if (mediaArtwork == null) {
                using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream("RadioIN.icon.png");
                using var image = new MemoryStream();
                stream.CopyTo(image);
                mediaArtwork = image.ToArray();
            }
            RefreshLiveFeatures();
            Check(systemControls != null && systemControls.IsEnabled && systemControls.DisplayUpdater.MusicProperties.Title == "Écho", "Panneau Windows avec titre du morceau");
            Check(systemControls!.DisplayUpdater.Thumbnail != null, "Pochette transmise à Windows");
            Check(systemControls!.IsPauseEnabled && systemControls.IsPlayEnabled && systemControls.IsStopEnabled, "Lecture, pause et arrêt Windows disponibles");
            preferences.WindowsControls = false;
            RefreshLiveFeatures();
            Check(systemControls == null, "Désactivation du panneau Windows");
            playing = false;
            Volume.Value = .42;
            fadeGain = .5;
            BeginStop();
            Check(!fadeTimer.IsEnabled && fadeGain == 1 && Volume.Value == .42, "Arrêt hors flux et volume préservé");
            ShowSettings(); Check(settingsWindow!.IsVisible, "Fenêtre de paramètres disponible"); settingsWindow.Close();
        } catch (Exception ex) { report.Add("ERROR: " + ex); Environment.ExitCode = 1; }
        File.WriteAllLines(path, report);
        Close();
    }
}
