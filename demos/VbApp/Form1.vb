Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports MQTTnet
#If NETFRAMEWORK Then
Imports MQTTnet.Client
#End If
Imports MQTTnet.Protocol
Imports SpiralLab.RealLink2

Public Class Form1
    Private Const SpeedTopic As String = "equipment/demo/VbApp/speed"
    Private Const RequestTopic As String = "winformApp/request"
    Private ReadOnly client As IMqtt
    Private ReadOnly pending As New Queue(Of LogEntry)()
    Private ReadOnly batch As New List(Of LogEntry)(32)
    Private skipped As Integer
    Private connectionRequested As Boolean
    Private connected As Boolean
    Private waitingForReply As Boolean
    Private closingWindow As Boolean

    ''' <summary>
    ''' Load only the controls in the designer.<br/>
    ''' 디자이너에서는 화면만 만듭니다.
    ''' </summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Main owns the client and disposes it after the window closes.<br/>
    ''' Main이 클라이언트를 전달하고 창이 닫히면 해제합니다.
    ''' </summary>
    Public Sub New(mqtt As IMqtt)
        Me.New()
        client = mqtt
        AddHandler client.OnMessageReceivedAsync, AddressOf ReceivedAsync
        AddHandler client.RequestReceivedAsync, AddressOf RequestReceivedAsync
        refreshTimer.Start()
        UpdateButtons()
    End Sub

    Private Async Sub ConnectClicked(sender As Object, e As EventArgs) Handles btnConnect.Click
        connectionRequested = True
        UpdateButtons()
        Try
            Await client.ConnectAsync()
            ' Receive our own writes as well as speed readings from other demos.
            ' 이 화면과 다른 데모에서 발행한 속도를 모두 수신합니다.
            Await client.SubscribeAsync("equipment/demo/+/speed")
        Catch ex As OperationCanceledException When Not connectionRequested
        Catch ex As Exception
            connectionRequested = client.IsConnected
            ShowError(ex)
        End Try
        UpdateButtons()
    End Sub

    Private Async Sub DisconnectClicked(sender As Object, e As EventArgs) Handles btnDisconnect.Click
        connectionRequested = False
        Try
            Await client.DisconnectAsync()
        Catch ex As Exception
            ShowError(ex)
        End Try
        UpdateButtons()
    End Sub

    Private Async Sub PublishClicked(sender As Object, e As EventArgs) Handles btnPublish.Click
        Try
            Await client.PublishAsync(SpeedTopic, 12.5, MqttQualityOfServiceLevel.AtLeastOnce)
            client.Logger.LogInformation("Published speed on {Topic}", SpeedTopic)
            QueueMessage(New LogEntry("Sent", SpeedTopic, "12.5"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub ReadClicked(sender As Object, e As EventArgs) Handles btnReadValue.Click
        ' Read the last delivery, which may still be the previous value.
        ' 마지막으로 수신한 값을 읽습니다. 아직 이전 값이 보일 수 있습니다.
        Dim sample As TopicValue = Nothing
        If client.TryRead(SpeedTopic, sample) Then
            QueueMessage(New LogEntry("Read", SpeedTopic, sample.Text & " mm/s"))
        Else
            QueueMessage(New LogEntry("Read", SpeedTopic, "No speed received yet."))
        End If
    End Sub

    Private Async Sub RequestClicked(sender As Object, e As EventArgs) Handles btnPublishResponse.Click
        waitingForReply = True
        UpdateButtons()
        Try
            QueueMessage(New LogEntry("Request", RequestTopic, "Waiting for reply"))
            Dim reply = Await client.RequestAsync(RequestTopic, New With {.[from] = "VbApp"}, TimeSpan.FromSeconds(5))
            QueueMessage(LogEntry.Preview(reply, "Reply"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            waitingForReply = False
            UpdateButtons()
        End Try
    End Sub

    ' MQTT callbacks never access the controls. A reply does not wait for a timer tick.
    ' MQTT 콜백에서는 컨트롤을 건드리지 않습니다. 요청은 타이머를 기다리지 않고 회신합니다.
    Private Function ReceivedAsync(e As MqttApplicationMessageReceivedEventArgs) As Task
        QueueMessage(LogEntry.Preview(e.ApplicationMessage, "Received"))
        Return Task.CompletedTask
    End Function

    Private Function RequestReceivedAsync(e As MqttApplicationMessageReceivedEventArgs) As Task
        QueueMessage(LogEntry.Preview(e.ApplicationMessage, "Request"))
        Return client.ReplyAsync(e.ApplicationMessage, New With {.[from] = "VbApp", .received = True})
    End Function

    Private Sub ShowError(ex As Exception)
        client.Logger.LogWarning(ex, "Demo MQTT operation failed")
        QueueMessage(New LogEntry("Error", "", ex.GetBaseException().Message))
    End Sub

    Private Sub QueueMessage(entry As LogEntry)
        SyncLock pending
            If pending.Count = 256 Then
                pending.Dequeue()
                skipped += 1
            End If
            pending.Enqueue(entry)
        End SyncLock
    End Sub

    ' Move a short batch to the UI thread, then release the lock before drawing.
    ' 화면 스레드에서 일부 항목만 꺼내고 잠금을 푼 뒤 화면을 그립니다.
    Private Sub RefreshMessages(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        If connected <> client.IsConnected Then UpdateButtons()
        SyncLock pending
            If pending.Count = 0 Then Return
            If skipped > 0 Then
                batch.Add(New LogEntry("Status", "", skipped.ToString() & " older messages skipped in this display."))
                skipped = 0
            End If
            While batch.Count < 32 AndAlso pending.Count > 0
                batch.Add(pending.Dequeue())
            End While
        End SyncLock
        listBox1.BeginUpdate()
        Try
            For Each entry In batch
                If listBox1.Items.Count = 300 Then listBox1.Items.RemoveAt(299)
                listBox1.Items.Insert(0, entry)
            Next
        Finally
            batch.Clear()
            listBox1.EndUpdate()
        End Try
    End Sub

    Private Sub UpdateButtons()
        If closingWindow Then Return
        If connected <> client.IsConnected Then
            connected = client.IsConnected
            Dim state = If(connected, "Connected", If(connectionRequested, "Reconnecting…", "Disconnected"))
            QueueMessage(New LogEntry("Status", "", state))
        End If
        btnConnect.Enabled = Not connectionRequested AndAlso Not connected
        btnDisconnect.Enabled = connectionRequested OrElse connected
        btnPublish.Enabled = connected
        btnPublishResponse.Enabled = connected AndAlso Not waitingForReply
    End Sub

    Private Sub ShowSelectedMessage(sender As Object, e As EventArgs) Handles listBox1.SelectedIndexChanged
        Dim selected = TryCast(listBox1.SelectedItem, LogEntry)
        payloadText.Text = If(selected Is Nothing, "Select a log entry to inspect its message.", selected.Details)
    End Sub

    ''' <inheritdoc/>
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If client IsNot Nothing Then
            closingWindow = True
            refreshTimer.Stop()
            RemoveHandler client.OnMessageReceivedAsync, AddressOf ReceivedAsync
            RemoveHandler client.RequestReceivedAsync, AddressOf RequestReceivedAsync
        End If
        MyBase.OnFormClosed(e)
    End Sub
End Class
