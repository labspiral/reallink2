using System;
#if !NETFRAMEWORK
using System.Buffers;
#endif
using System.Text;
using MQTTnet;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SpiralLab.RealLink2.Demos
{
    /// <summary>
    /// Formats a message for the log and its details pane.<br/>
    /// 로그 목록과 상세 영역에 표시할 메시지를 구성합니다.
    /// </summary>
    internal sealed class DemoLogEntry
    {
        internal const int HistoryLimit = 300;
        internal const string SelectMessage = "Select a log entry to inspect its message.";
        private const int PreviewBytes = 2048;
        private readonly string text;
        internal bool Truncated { get; }
        internal string Topic { get; }

        internal DemoLogEntry(string kind, string topic, string text, bool truncated = false)
        {
            this.text = text;
            Truncated = truncated;
            Topic = topic;
            var singleLine = text.Replace('\r', ' ').Replace('\n', ' ');
            string preview = singleLine.Length > 100 ? singleLine.Substring(0, 100) + "…" : singleLine;
            string label = $"{DateTime.Now:HH:mm:ss.fff}  [{kind}]";
            string subject = topic == null ? label : $"{label}  {topic}";
            Summary = string.IsNullOrEmpty(preview) ? subject : $"{subject}  {preview}";
        }

        // Copy only the preview before the MQTT callback returns. There is no UI or thread state here.
        // 수신 콜백이 반환되기 전에 미리보기만 복사합니다. 표시 형식만 담당합니다.
        internal static DemoLogEntry Preview(MqttApplicationMessage message, string kind)
        {
#if NETFRAMEWORK
            // MQTTnet 4 exposes a segment, including its starting offset.
            // MQTTnet 4에서는 배열의 시작 위치와 길이를 함께 사용합니다.
            var payload = message.PayloadSegment;
            int length = Math.Min(payload.Count, PreviewBytes);
            var preview = length == 0 ? "" : Encoding.UTF8.GetString(payload.Array, payload.Offset, length);
            bool truncated = payload.Count > length;
#else
            var payload = message.Payload;
            int length = (int)Math.Min(payload.Length, PreviewBytes);
            var slice = payload.Slice(0, length);
            var preview = Encoding.UTF8.GetString(slice.ToArray());
            bool truncated = payload.Length > length;
#endif
            return new DemoLogEntry(kind, message.Topic, preview, truncated);
        }

        internal static DemoLogEntry Status(string text, string kind = "Status", string topic = null) =>
            new DemoLogEntry(kind, topic, text);

        /// <summary>
        /// The timestamp, direction, topic, and short preview for the list.<br/>
        /// 목록에 표시할 시각, 방향, 토픽, 짧은 미리보기입니다.
        /// </summary>
        public string Summary { get; }

        /// <summary>
        /// The text or formatted JSON for the selected entry.<br/>
        /// 선택한 항목의 텍스트 또는 정렬된 JSON입니다.
        /// </summary>
        public string Details
        {
            get
            {
                if (Truncated)
                    return text + "\n\n… Preview limited to 2048 Bytes.";
                if (string.IsNullOrEmpty(text))
                    return "(Empty payload)";
                try { return JToken.Parse(text).ToString(Formatting.Indented); }
                catch (JsonReaderException) { return text; }
            }
        }

        /// <inheritdoc />
        public override string ToString() => Summary;
    }
}
