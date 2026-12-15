#If Not NETFRAMEWORK Then
Imports System.Buffers
#End If
Imports System.Text
Imports MQTTnet
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

' Keep the preview small. Format JSON only when a row is selected.
' 짧은 미리보기만 보관하고 행을 선택할 때만 JSON을 정렬합니다.
Friend Class LogEntry
    Private ReadOnly summary As String
    Private ReadOnly text As String

    Friend Sub New(kind As String, topic As String, message As String)
        text = message
        Dim line = message.Replace(vbCr, " ").Replace(vbLf, " ")
        If line.Length > 100 Then line = line.Substring(0, 100) & "…"
        summary = DateTime.Now.ToString("HH:mm:ss.fff") & "  [" & kind & "]  " & topic & "  " & line
    End Sub

    Friend Shared Function Preview(message As MqttApplicationMessage, kind As String) As LogEntry
        Const limit As Integer = 2048
#If NETFRAMEWORK Then
        Dim payload = message.PayloadSegment
        Dim length As Integer = Math.Min(payload.Count, limit)
        Dim value = If(length = 0, "", Encoding.UTF8.GetString(payload.Array, payload.Offset, length))
        Dim truncated = payload.Count > length
#Else
        Dim payload = message.Payload
        Dim length As Integer = CInt(Math.Min(payload.Length, CLng(limit)))
        Dim value = Encoding.UTF8.GetString(payload.Slice(0, length).ToArray())
        Dim truncated = payload.Length > length
#End If
        If truncated Then value &= vbCrLf & "… Preview limited to 2048 Bytes."
        Return New LogEntry(kind, message.Topic, value)
    End Function

    Friend ReadOnly Property Details As String
        Get
            If String.IsNullOrEmpty(text) Then Return "(Empty payload)"
            Try
                Return JToken.Parse(text).ToString(Formatting.Indented)
            Catch ex As JsonReaderException
                Return text
            End Try
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return summary
    End Function
End Class
