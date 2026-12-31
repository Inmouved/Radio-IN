using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Interop;
using Windows.Media;
using Windows.Storage.Streams;

namespace RadioIN;

[ComImport, Guid("ddb0472d-c911-4a1f-86d9-dc3d71a95f5a"), InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
interface IMediaControlsInterop
{
    [return: MarshalAs(UnmanagedType.IInspectable)]
    object GetForWindow(IntPtr window, ref Guid interfaceId);
}

public partial class MainWindow
{
    SystemMediaTransportControls? systemControls;
    string mediaTrack = "";
    byte[]? mediaArtwork, publishedArtwork;
    DateTime mediaRetryAt;

    void UpdateWindowsMedia(bool listening)
    {
        if (!preferences.WindowsControls) { ReleaseWindowsMedia(); return; }
        if (systemControls == null && (!playing || DateTime.UtcNow < mediaRetryAt)) return;
        try {
            if (systemControls == null) {
                var factory = (IMediaControlsInterop)WindowsRuntimeMarshal.GetActivationFactory(typeof(SystemMediaTransportControls));
                var iid = new Guid("99fa3ff4-1742-42a6-902e-087d41f965ec");
                systemControls = (SystemMediaTransportControls)factory.GetForWindow(new WindowInteropHelper(this).Handle, ref iid);
                systemControls.ButtonPressed += MediaButtonPressed;
                systemControls.IsPlayEnabled = systemControls.IsPauseEnabled = systemControls.IsStopEnabled = true;
                systemControls.IsEnabled = true;
            }
            var status = !playing ? MediaPlaybackStatus.Stopped : listening ? MediaPlaybackStatus.Playing : MediaPlaybackStatus.Changing;
            if (systemControls.PlaybackStatus != status) systemControls.PlaybackStatus = status;
            bool available = playing && CurrentTrackAvailable;
            var key = available ? SongTitle.Text + "\n" + Artist.Text : "Radio IN";
            var artwork = available ? mediaArtwork : null;
            if (key == mediaTrack && artwork == publishedArtwork) return;
            var display = systemControls.DisplayUpdater;
            display.ClearAll();
            display.Type = MediaPlaybackType.Music;
            display.MusicProperties.Title = available ? SongTitle.Text : "Radio IN";
            display.MusicProperties.Artist = available ? Artist.Text : "";
            display.MusicProperties.AlbumTitle = "Radio IN";
            if (artwork != null)
                display.Thumbnail = RandomAccessStreamReference.CreateFromStream(new MemoryStream(artwork, false).AsRandomAccessStream());
            display.Update();
            mediaTrack = key;
            publishedArtwork = artwork;
        } catch (Exception ex) {
            LocalLog.Write("Panneau multimédia Windows", ex);
            ReleaseWindowsMedia();
            mediaRetryAt = DateTime.UtcNow.AddMinutes(1);
        }
    }

    void MediaButtonPressed(SystemMediaTransportControls sender, SystemMediaTransportControlsButtonPressedEventArgs args)
    {
        var button = args.Button;
        if (Dispatcher.HasShutdownStarted) return;
        Dispatcher.BeginInvoke(new Action(() => {
            if (closed || sender != systemControls) return;
            if (button == SystemMediaTransportControlsButton.Play) ExecuteMediaCommand(46);
            else if (button == SystemMediaTransportControlsButton.Pause || button == SystemMediaTransportControlsButton.Stop)
                ExecuteMediaCommand(13);
        }));
    }

    void ReleaseWindowsMedia()
    {
        if (systemControls == null) return;
        try {
            systemControls.ButtonPressed -= MediaButtonPressed;
            systemControls.PlaybackStatus = MediaPlaybackStatus.Closed;
            systemControls.IsEnabled = false;
        } catch (Exception ex) { LocalLog.Write("Fermeture du panneau multimédia Windows", ex); }
        systemControls = null;
        mediaTrack = "";
        publishedArtwork = null;
    }
}
