using System.Net.WebSockets;
using System.Text.Json;
using Windows.Media.Control;

namespace MediaControl;

internal static class Program
{
    private const string Prefix = "com.local.mediacontrol.";
    private static readonly ClientWebSocket Socket = new();

    private static async Task Main(string[] args)
    {
        if (args.Contains("--self-test")) { await SelfTest.Run(); return; }
        try
        {
            var options = new Dictionary<string, string>();
            for (int i = 0; i + 1 < args.Length; i += 2) options[args[i]] = args[i + 1];
            await Socket.ConnectAsync(new Uri($"ws://127.0.0.1:{options["-port"]}"), CancellationToken.None);
            await Send(new { @event = options["-registerEvent"], uuid = options["-pluginUUID"] });
            var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            byte[] buffer = new byte[8192];
            while (Socket.State == WebSocketState.Open)
            {
                using var message = new MemoryStream();
                WebSocketReceiveResult result;
                do
                {
                    result = await Socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    if (result.MessageType == WebSocketMessageType.Close) return;
                    message.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);
                try
                {
                    using var doc = JsonDocument.Parse(message.ToArray());
                    var root = doc.RootElement;
                    if (Get(root, "event") != "keyUp") continue;
                    string context = Get(root, "context"), action = Get(root, "action");
                    if (context.Length == 0 || !action.StartsWith(Prefix, StringComparison.Ordinal)) continue;
                    bool success = false;
                    try
                    {
                        var session = manager.GetCurrentSession();
                        success = session != null && await Execute(new WindowsMediaSession(session), action[Prefix.Length..]);
                    }
                    catch (Exception e) { Log(e); }
                    if (!success) await Send(new { @event = "showAlert", context });
                }
                catch (Exception e) { Log(e); }
            }
        }
        catch (Exception e) { Log(e); }
    }

    internal static async Task<bool> Execute(IMediaSession session, string command) => command switch
    {
        "play" => await session.Play(),
        "pause" => await session.Pause(),
        "stop" => await session.Stop(),
        "next" => await session.Next(),
        "previous" => await session.Previous(),
        "forward" => await Seek(session, TimeSpan.FromSeconds(10)),
        "rewind" => await Seek(session, TimeSpan.FromSeconds(-10)),
        _ => false
    };

    private static async Task<bool> Seek(IMediaSession session, TimeSpan delta)
    {
        var (position, min, max) = session.Timeline();
        if (max <= min) return false;
        long target = Math.Clamp(position.Ticks + delta.Ticks, min.Ticks, max.Ticks);
        return await session.Seek(target);
    }

    private static string Get(JsonElement e, string name) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
    private static async Task Send(object message) => await Socket.SendAsync(JsonSerializer.SerializeToUtf8Bytes(message), WebSocketMessageType.Text, true, CancellationToken.None);
    private static void Log(Exception e) { try { File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "plugin.log"), $"{DateTime.Now:u} {e}\n"); } catch { } }
}

internal interface IMediaSession
{
    Task<bool> Play(); Task<bool> Pause(); Task<bool> Stop(); Task<bool> Next(); Task<bool> Previous();
    (TimeSpan position, TimeSpan min, TimeSpan max) Timeline();
    Task<bool> Seek(long ticks);
}

internal sealed class WindowsMediaSession(GlobalSystemMediaTransportControlsSession session) : IMediaSession
{
    public async Task<bool> Play() => await session.TryPlayAsync();
    public async Task<bool> Pause() => await session.TryPauseAsync();
    public async Task<bool> Stop() => await session.TryStopAsync();
    public async Task<bool> Next() => await session.TrySkipNextAsync();
    public async Task<bool> Previous() => await session.TrySkipPreviousAsync();
    public (TimeSpan position, TimeSpan min, TimeSpan max) Timeline()
    {
        var timeline = session.GetTimelineProperties();
        var position = timeline.Position;
        var playback = session.GetPlaybackInfo();
        if (playback.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
        {
            var elapsed = DateTimeOffset.UtcNow - timeline.LastUpdatedTime;
            if (elapsed > TimeSpan.Zero && elapsed < TimeSpan.FromDays(1))
            {
                var rate = playback.PlaybackRate ?? 1.0;
                if (double.IsFinite(rate) && rate >= 0 && rate <= 16)
                    position += TimeSpan.FromTicks((long)(elapsed.Ticks * rate));
            }
        }
        return (position, timeline.MinSeekTime, timeline.MaxSeekTime);
    }
    public async Task<bool> Seek(long ticks) => await session.TryChangePlaybackPositionAsync(ticks);
}
