// Example Unity-side telemetry sender.
// Production recommendation: prefer server-authoritative events whenever possible.
// Never trust client telemetry for punishment decisions; use it only as one optional signal.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public sealed class PixelWorldsBotTelemetry : MonoBehaviour
{
    [SerializeField] private string botGuardEndpoint = "https://your-server.example.com/events";
    [SerializeField] private string playerId = "player-id";
    [SerializeField] private string sessionId = "session-id";
    [SerializeField] private string worldId = "world-id";

    public void LogMove(int x, int y) => _ = Send("Move", x, y, null);
    public void LogMine(int x, int y) => _ = Send("Mine", x, y, null);
    public void LogFishHook(int reactionMs) => _ = Send("FishHook", null, null, new Dictionary<string, string>
    {
        ["reactionMs"] = reactionMs.ToString()
    });

    private async Task Send(string action, int? x, int? y, Dictionary<string, string> meta)
    {
        var unixMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var json = BuildJson(playerId, sessionId, worldId, action, unixMs, x, y, meta);

        using var request = new UnityWebRequest(botGuardEndpoint, "POST");
        request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        await request.SendWebRequest();
    }

    private static string BuildJson(string playerId, string sessionId, string worldId, string action, long unixMs, int? x, int? y, Dictionary<string, string> meta)
    {
        var sb = new StringBuilder();
        sb.Append('{');
        Append(sb, "playerId", playerId); sb.Append(',');
        Append(sb, "sessionId", sessionId); sb.Append(',');
        Append(sb, "worldId", worldId); sb.Append(',');
        Append(sb, "action", action); sb.Append(',');
        sb.Append("\"unixMs\":").Append(unixMs);
        if (x.HasValue) sb.Append(",\"x\":").Append(x.Value);
        if (y.HasValue) sb.Append(",\"y\":").Append(y.Value);
        if (meta != null && meta.Count > 0)
        {
            sb.Append(",\"meta\":{");
            var first = true;
            foreach (var pair in meta)
            {
                if (!first) sb.Append(',');
                Append(sb, pair.Key, pair.Value);
                first = false;
            }
            sb.Append('}');
        }
        sb.Append('}');
        return sb.ToString();
    }

    private static void Append(StringBuilder sb, string key, string value)
    {
        sb.Append('"').Append(Escape(key)).Append("\":\"").Append(Escape(value)).Append('"');
    }

    private static string Escape(string value)
    {
        return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
