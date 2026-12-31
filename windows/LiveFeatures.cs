using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace RadioIN;
public partial class MainWindow
{
    readonly DispatcherTimer fadeTimer = new() { Interval = TimeSpan.FromMilliseconds(35) };
    readonly Stopwatch fadeClock = new();
    double fadeGain = 1, fadeStart;
    int durationSeconds, initialElapsed;
    readonly Stopwatch trackClock = new();
    readonly Dictionary<string,DateTime> announcedFavorites = new();

    void InitializeLiveFeatures()
    {
        fadeTimer.Tick += (_, _) => AdvanceFade();
        Closing += (_, _) => {
            fadeTimer.Stop();
            discord?.Dispose();
            ReleaseWindowsMedia();
        };
        if (Environment.GetCommandLineArgs().Contains("--live-features-test"))
            Loaded += async (_, _) => { await WaitForStartup(); await TestLiveFeatures(); };
    }

    void StartStream()
    {
        fadeTimer.Stop();
        fadeClock.Reset();
        fadeGain = preferences.AudioFade ? 0 : 1;
        ApplyEffectiveVolume();
        audio!.Play(Origin + "/listen/radio_in/radio.mp3");
        ApplyEffectiveVolume();
        connecting = progressAt = DateTime.UtcNow;
        lastAudioTime = 0;
        if (fadeGain == 0) fadeTimer.Start();
        RefreshLiveFeatures();
    }

    void BeginStop()
    {
        if (preferences.AudioFade && audio?.State == 3 && !muted && fadeGain > 0) {
            fadeStart = fadeGain;
            fadeClock.Restart();
            fadeTimer.Start();
        } else FinishStop();
        RefreshLiveFeatures();
    }

    void FinishStop()
    {
        fadeTimer.Stop();
        fadeClock.Reset();
        audio?.Stop();
        fadeGain = 1;
        RefreshLiveFeatures();
    }

    void AdvanceFade()
    {
        if (playing && !fadeClock.IsRunning) {
            if (audio?.State != 3 || audio.Time <= 0) return;
            fadeClock.Start();
        }
        double fraction = Math.Min(1, fadeClock.Elapsed.TotalMilliseconds / (playing ? 850 : 500));
        fadeGain = playing ? fraction : fadeStart * (1 - fraction);
        ApplyEffectiveVolume();
        if (fraction < 1) return;
        fadeTimer.Stop();
        if (!playing) FinishStop();
    }

    void ReadTrackTiming(System.Text.Json.JsonElement now)
    {
        int.TryParse(S(now, "duration"), out durationSeconds);
        if (!int.TryParse(S(now, "elapsed"), out initialElapsed)) {
            long seconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - currentPlayedAt;
            initialElapsed = seconds >= 0 && seconds <= 86400 ? (int)seconds : -1;
        }
        if (durationSeconds > 86400 || initialElapsed < 0) durationSeconds = 0;
        trackClock.Restart();
    }

    static string TrackTime(int seconds) => (seconds / 60) + ":" + (seconds % 60).ToString("00");

    bool CurrentTrackAvailable => metadataOnline && currentSongId.Length != 0 &&
        !string.IsNullOrWhiteSpace(SongTitle.Text) && trackClock.IsRunning && trackClock.Elapsed.TotalSeconds < 60 &&
        (durationSeconds <= 0 || initialElapsed + trackClock.Elapsed.TotalSeconds < durationSeconds);

    bool QueueIsFresh => upcoming != null && !upcoming.Stale &&
        DateTime.UtcNow - upcoming.UpdatedUtc <= TimeSpan.FromSeconds(90);

    void RenderLiveInfo()
    {
        bool expanded = displayMode == 0 || displayMode == 2;
        bool progress = expanded && preferences.ShowTrackProgress && durationSeconds > 0 && CurrentTrackAvailable;
        TrackProgress.Visibility = progress ? Visibility.Visible : Visibility.Collapsed;
        if (progress) {
            int elapsed = Math.Min(durationSeconds, initialElapsed + (int)trackClock.Elapsed.TotalSeconds);
            ElapsedLabel.Text = TrackTime(elapsed);
            RemainingLabel.Text = "−" + TrackTime(durationSeconds - elapsed);
            ((ScaleTransform)ProgressFill.RenderTransform).ScaleX = (double)elapsed / durationSeconds;
        }
        var next = expanded && preferences.ShowNextTrack && QueueIsFresh
            ? upcoming!.Tracks.FirstOrDefault(t => !string.IsNullOrWhiteSpace(t.Title) &&
                (!t.ExpectedUtc.HasValue || t.ExpectedUtc.Value > DateTime.UtcNow)) : null;
        NextRow.Visibility = next != null ? Visibility.Visible : Visibility.Collapsed;
        NextTrackLabel.Text = next == null ? "" : next.Title + (next.Artist.Length > 0 ? " · " + next.Artist : "");
        NextTrackLabel.ToolTip = NextTrackLabel.Text;
        LiveInfo.Visibility = progress || next != null ? Visibility.Visible : Visibility.Collapsed;
    }

    static string SongKey(string title, string artist) =>
        NormalizeSearch(title).Trim() + "\n" + NormalizeSearch(artist).Trim();

    void AlertUpcomingFavorites()
    {
        if (!QueueIsFresh || !preferences.FavoriteAlerts) return;
        var now = DateTime.UtcNow;
        var favorites = new HashSet<string>(preferences.Favorites.Select(f => SongKey(f.Title, f.Artist)));
        var matches = upcoming!.Tracks.Where(t => (!t.ExpectedUtc.HasValue || t.ExpectedUtc > now)
            && favorites.Contains(SongKey(t.Title, t.Artist))).ToList();
        var alerts = new List<string>();
        foreach (var track in matches) {
            string key = SongKey(track.Title, track.Artist);
            if (!announcedFavorites.ContainsKey(key))
                alerts.Add(track.Artist + " — " + track.Title + (track.ExpectedUtc.HasValue
                    ? " · vers " + track.ExpectedUtc.Value.ToLocalTime().ToString("HH:mm") : ""));
            announcedFavorites[key] = now;
        }
        foreach (var key in announcedFavorites.Where(p => now - p.Value > TimeSpan.FromMinutes(2)).Select(p => p.Key).ToList())
            announcedFavorites.Remove(key);
        if (alerts.Count == 0) return;
        string message = "♥ À venir · " + string.Join("\n", alerts);
        if (IsVisible) ShowInlineNotice(message);
        else if (!testMode) tray?.ShowBalloonTip(7000, "Radio IN · Favoris à venir", message, System.Windows.Forms.ToolTipIcon.Info);
    }

    static string SearchLink(string prefix, string artist, string title) =>
        prefix + Uri.EscapeDataString((artist + " " + title).Trim());

    MenuItem MusicSearchMenu(Func<(string Artist, string Title)> selection)
    {
        var menu = new MenuItem { Header = "Rechercher le morceau sur" };
        void Add(string name, string prefix)
        {
            var item = new MenuItem { Header = name };
            item.Click += (_, _) => {
                var song = selection();
                if (string.IsNullOrWhiteSpace(song.Title)) { ShowInlineNotice("Sélectionnez un titre."); return; }
                try {
                    var link = SearchLink(prefix, song.Artist, song.Title);
                    Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
                } catch (Exception ex) {
                    LocalLog.Write("Recherche musicale", ex);
                    ShowInlineNotice("Impossible d’ouvrir le navigateur.");
                }
            };
            menu.Items.Add(item);
        }
        Add("Spotify", "https://open.spotify.com/search/");
        Add("YouTube Music", "https://music.youtube.com/search?q=");
        Add("Deezer", "https://www.deezer.com/search/");
        return menu;
    }

    void RefreshLiveFeatures()
    {
        if (closed || !IsLoaded) return;
        RenderLiveInfo();
        bool listening = playing && !retryAt.HasValue && audio?.State == 3;
        UpdateDiscord(listening);
        UpdateWindowsMedia(listening);
    }
}
