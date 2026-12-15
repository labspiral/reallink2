Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    Sub Main(args As String())
        Dim port As Integer = 1883
        If args.Length > 0 AndAlso Not args(0).StartsWith("--") Then port = Integer.Parse(args(0))
        Dim config As New RealLinkModuleConfig With {
            .ClientId = "VbApp", .PortNo = port,
            .IsAutoReconnect = True, .IsUseSharedMemory = False
        }

        ' Ctrl+C stops a standalone process. --once runs the same lifecycle for one sample.
        ' 직접 실행한 모듈은 Ctrl+C로 중지합니다. --once는 같은 수명 주기로 샘플 하나를 확인합니다.
        Using stopSource As New CancellationTokenSource()
            Using sample As New SpeedModule(config, stopSource, Array.IndexOf(args, "--once") >= 0)
                If sample.Once Then stopSource.CancelAfter(TimeSpan.FromSeconds(12))
                AddHandler Console.CancelKeyPress, Sub(sender, e)
                                                      e.Cancel = True
                                                      stopSource.Cancel()
                                                  End Sub
                ModuleHost.RunAsync(sample, "default", stopSource.Token).GetAwaiter().GetResult()
                If sample.Once AndAlso Not sample.Verified Then Environment.ExitCode = 1
            End Using
        End Using
    End Sub

    Private Class SpeedModule
        Inherits RealLinkClient

        Private ReadOnly stopSource As CancellationTokenSource
        Public ReadOnly Once As Boolean
        Public Verified As Boolean

        Public Sub New(config As RealLinkModuleConfig, source As CancellationTokenSource, oneSample As Boolean)
            MyBase.New(config)
            stopSource = source
            Once = oneSample
        End Sub

        Protected Overrides Async Function OnStartingAsync(token As CancellationToken) As Task
            ' Subscribe before publishing so the broker can send our sample back.
            ' 먼저 구독한 뒤 발행해야 브로커가 돌려주는 샘플을 받을 수 있습니다.
            Dim topic = "equipment/demo/" & Config.ClientId & "/speed"
            Topics.Forget(topic)
            Verified = False
            Await MyBase.OnStartingAsync(token)
            Await SubscribeAsync("equipment/demo/+/speed", cancellationToken:=token)
            Await PublishAsync(topic, 12.5, MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce, cancellationToken:=token)
            Logger.LogInformation("Published speed on {Topic}", topic)
        End Function

        Protected Overrides Async Function ExecuteAsync(token As CancellationToken) As Task
            Dim topic = "equipment/demo/" & Config.ClientId & "/speed"
            Dim value As TopicValue = Nothing
            Dim timer = Diagnostics.Stopwatch.StartNew()
            While Not TryRead(topic, value)
                If timer.Elapsed.TotalSeconds > 5 Then Throw New TimeoutException("No speed sample")
                Await Task.Delay(20, token)
            End While
            Verified = (value.ReadJson(Of Double)() = 12.5)
            Console.WriteLine("{0} = {1} mm/s", topic, value.Text)
            If Once Then stopSource.Cancel()
            Await Task.Delay(Timeout.Infinite, token)
        End Function
    End Class
End Module
