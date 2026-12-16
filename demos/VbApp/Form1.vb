Imports System.Globalization
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports MQTTnet.Protocol
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SpiralLab.RealLink2

''' <summary>
''' Publish a simulated move and read the three feedback topics.<br/>
''' 모의 이동 명령을 발행하고 세 토픽에서 처리 상태와 결과를 읽습니다.
''' </summary>
Public Class Form1
    Private ReadOnly client As IMqtt
    Private connectionRequested As Boolean
    Private subscribed As Boolean
    Private busy As Boolean
    Private waitingForResult As Boolean

    ''' <summary>
    ''' Load just the controls in the designer.<br/>
    ''' 디자이너에서는 컨트롤만 만듭니다.
    ''' </summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Main supplies the client and disposes it after the window closes.<br/>
    ''' Main이 클라이언트를 전달하고 창이 닫히면 해제합니다.
    ''' </summary>
    Public Sub New(mqtt As IMqtt)
        Me.New()
        client = mqtt
        ' Reply only to a query for this app. / 이 앱의 조회 토픽에만 회신합니다.
        AddHandler client.RequestReceivedAsync,
            Async Function(e)
                If e.ApplicationMessage.Topic = "VbApp/request" Then
                    Await client.ReplyAsync(e.ApplicationMessage, New With {.from = "VbApp", .online = True})
                End If
            End Function
        refreshTimer.Start()
        UpdateButtons()
    End Sub

    Private Async Sub ConnectClicked(sender As Object, e As EventArgs) Handles btnConnect.Click
        connectionRequested = True
        UpdateButtons()
        Try
            Await client.ConnectAsync()
        Catch ex As OperationCanceledException When Not connectionRequested
        Catch ex As Exception
            connectionRequested = False
            ShowError(ex)
        End Try
    End Sub

    Private Async Sub SubscribeClicked(sender As Object, e As EventArgs) Handles btnSubscribe.Click
        ' Subscribe before sending a command so even the first update can arrive.
        ' 첫 상태부터 받을 수 있도록 명령 발행 전에 구독합니다.
        busy = True
        UpdateButtons()
        Try
            Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result", "VbApp/request"})
            If IsDisposed OrElse Disposing Then Return
            subscribed = True
            lblHint.Text = "Subscribed. Publish a move or read the latest values."
        Catch ex As Exception
            ShowError(ex)
        Finally
            busy = False
        End Try
    End Sub

    ' Query the service without waiting for motion. / 이동 완료와 별개로 서비스 상태를 조회합니다.
    Private Async Sub RequestClicked(sender As Object, e As EventArgs) Handles btnRequest.Click
        busy = True
        UpdateButtons()
        Try
            Dim reply = Await client.RequestAsync("serviceApp/request",
                New With {.operation = "GetStatus"}, TimeSpan.FromSeconds(3))
            If IsDisposed OrElse Disposing Then Return
            lblHint.Text = PayloadHelper.FromString(reply)
        Catch ex As Exception
            ShowError(ex)
        Finally
            busy = False
        End Try
    End Sub

    Private Async Sub PublishClicked(sender As Object, e As EventArgs) Handles btnPublish.Click
        Dim position As Decimal
        If Not Decimal.TryParse(txtTarget.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, position) OrElse
            position < 0 OrElse position > 1000 Then
            lblHint.Text = "Enter a target from 0 to 1000. Use a decimal point, e.g. 12.5."
            Return
        End If

        ' Publish completion confirms delivery to the broker. Check the result ID separately.
        ' 발행 완료는 브로커의 수신을 뜻합니다. 이동 결과는 별도로 ID를 비교합니다.
        Dim id As String = Guid.NewGuid().ToString("N")
        Dim move = New With {.id = id, .command = "Move", .position = position}
        ' Clear only this client's cached result. A later result still needs an ID check.
        ' 이 앱에 저장된 이전 결과만 지웁니다. 이후에 도착하는 결과는 ID를 확인합니다.
        client.Topics.Forget("motion/x/result")
        waitingForResult = True
        txtCommandId.Text = id
        lblMatch.Text = "Waiting for result"
        txtResult.Clear()
        busy = True
        UpdateButtons()
        Try
            Await client.PublishAsync("motion/x/cmd", move, MqttQualityOfServiceLevel.AtLeastOnce)
            If IsDisposed OrElse Disposing Then Return
            client.Logger.LogInformation("Published Move {Id} to {Position}", id, position)
            lblHint.Text = "Published. Compare the result ID with the command ID."
        Catch ex As Exception
            If IsDisposed OrElse Disposing Then Return
            If waitingForResult Then lblMatch.Text = "Outcome unknown"
            ShowError(ex)
        Finally
            busy = False
        End Try
    End Sub

    Private Sub ReadClicked(sender As Object, e As EventArgs) Handles btnRead.Click
        ReadValues()
    End Sub

    Private Sub ReadValues()
        ' TryRead only sees the latest local value. Some updates may still be in transit.
        ' TryRead는 수신된 최신값만 읽습니다. 아직 이전 값이 보일 수도 있습니다.
        Dim value As TopicValue = Nothing
        If client.TryRead("motion/x/state", value) Then txtState.Text = value.Text.Trim(""""c)
        If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
        If client.TryRead("motion/x/result", value) AndAlso txtResult.Text <> value.Text Then
            txtResult.Text = value.Text
            Try
                Dim id = JObject.Parse(value.Text)("id")?.ToString()
                Dim matched As Boolean = Not String.IsNullOrEmpty(id) AndAlso id = txtCommandId.Text
                If matched Then waitingForResult = False
                lblMatch.Text = If(matched, "Matched", "Different ID")
            Catch ex As JsonException
                lblMatch.Text = "Invalid result"
            End Try
        End If
    End Sub

    Private Async Sub DisconnectClicked(sender As Object, e As EventArgs) Handles btnDisconnect.Click
        connectionRequested = False
        subscribed = False
        busy = True
        UpdateButtons()
        Try
            Await client.DisconnectAsync()
        Catch ex As Exception
            ShowError(ex)
        Finally
            busy = False
        End Try
    End Sub

    Private Sub RefreshTick(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        UpdateButtons()
        If client.IsConnected AndAlso subscribed AndAlso chkAutoRead.Checked Then ReadValues()
    End Sub

    Private Sub UpdateButtons()
        Dim connected As Boolean = client.IsConnected
        If waitingForResult AndAlso (Not connected OrElse Not connectionRequested) Then
            lblMatch.Text = "Outcome unknown"
        End If
        lblStatus.Text = If(connected, "Connected", If(connectionRequested, "Connecting…", "Disconnected"))
        btnConnect.Enabled = Not busy AndAlso Not connectionRequested AndAlso Not connected
        btnDisconnect.Enabled = Not busy AndAlso (connectionRequested OrElse connected)
        btnSubscribe.Enabled = Not busy AndAlso connected AndAlso Not subscribed
        btnPublish.Enabled = Not busy AndAlso connected AndAlso subscribed
        btnRequest.Enabled = Not busy AndAlso connected
        btnRead.Enabled = connected AndAlso subscribed
    End Sub

    Private Sub ShowError(ex As Exception)
        If IsDisposed OrElse Disposing Then Return
        client.Logger.LogWarning(ex, "Demo MQTT operation failed")
        lblHint.Text = ex.GetBaseException().Message
    End Sub
End Class
