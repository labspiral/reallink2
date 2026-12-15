using System;
#if !NETFRAMEWORK
using System.Buffers;
#endif
using System.Collections.Generic;
using System.Text;
using MQTTnet;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SpiralLab.RealLink2.Demos
{
    internal sealed class DemoInbox
    {
        internal const int Capacity = 256;
        private const int PreviewBytes = 2048;
        private readonly object gate = new object();
        private readonly Queue<DemoLogEntry> pending = new Queue<DemoLogEntry>(Capacity);
        private long skipped;

        // Store a small preview before leaving the receive callback.
        // 수신 콜백이 끝나기 전에 크기가 제한된 미리보기만 보관합니다.
        internal void Record(MqttApplicationMessage message, string kind = "Received")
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
            lock (gate)
            {
                if (pending.Count == Capacity)
                {
                    pending.Dequeue();
                    skipped++;
                }
                pending.Enqueue(new DemoLogEntry(kind, message.Topic, preview, truncated));
            }
        }

        internal long Drain(List<DemoLogEntry> batch, int maximum)
        {
            batch.Clear();
            lock (gate)
            {
                while (batch.Count < maximum && pending.Count > 0)
                    batch.Add(pending.Dequeue());
                long skippedSinceDrain = skipped;
                skipped = 0;
                return skippedSinceDrain;
            }
        }
    }

    /// <summary>
    /// Formats a message for the log and its details pane.<br/>
    /// 로그 목록과 상세 영역에 표시할 메시지를 구성합니다.
    /// </summary>
    public sealed class DemoLogEntry
    {
        internal const int HistoryLimit = 300;
        internal const string SelectMessage = "Select a log entry to inspect its message.";
        internal const string ValueTopic = "a/test";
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

        internal static DemoLogEntry Status(string text, string kind = "Status", string topic = null) =>
            new DemoLogEntry(kind, topic, text);

        internal static DemoLogEntry ReadValue(IMqtt client)
        {
            if (client.TryRead(ValueTopic, out TopicValue value))
                return Status(value.Text, "Read", ValueTopic);
            return Status("No value received yet.", "Read", ValueTopic);
        }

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
