<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits Global.System.Windows.Forms.Form

    Private components As Global.System.ComponentModel.IContainer

    ''' <inheritdoc/>
    <Global.System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New Global.System.ComponentModel.Container()
        Me.refreshTimer = New Global.System.Windows.Forms.Timer(Me.components)
        Me.lblTitle = New Global.System.Windows.Forms.Label()
        Me.lblStatus = New Global.System.Windows.Forms.Label()
        Me.btnConnect = New Global.System.Windows.Forms.Button()
        Me.btnSubscribe = New Global.System.Windows.Forms.Button()
        Me.btnRequest = New Global.System.Windows.Forms.Button()
        Me.btnDisconnect = New Global.System.Windows.Forms.Button()
        Me.commandPanel = New Global.System.Windows.Forms.Panel()
        Me.lblCommand = New Global.System.Windows.Forms.Label()
        Me.lblCommandTopic = New Global.System.Windows.Forms.Label()
        Me.lblMove = New Global.System.Windows.Forms.Label()
        Me.txtTarget = New Global.System.Windows.Forms.TextBox()
        Me.btnPublish = New Global.System.Windows.Forms.Button()
        Me.lblCommandId = New Global.System.Windows.Forms.Label()
        Me.txtCommandId = New Global.System.Windows.Forms.TextBox()
        Me.feedbackPanel = New Global.System.Windows.Forms.Panel()
        Me.lblLatest = New Global.System.Windows.Forms.Label()
        Me.lblMatch = New Global.System.Windows.Forms.Label()
        Me.chkAutoRead = New Global.System.Windows.Forms.CheckBox()
        Me.btnRead = New Global.System.Windows.Forms.Button()
        Me.lblState = New Global.System.Windows.Forms.Label()
        Me.txtState = New Global.System.Windows.Forms.TextBox()
        Me.lblPosition = New Global.System.Windows.Forms.Label()
        Me.txtPosition = New Global.System.Windows.Forms.TextBox()
        Me.lblResult = New Global.System.Windows.Forms.Label()
        Me.txtResult = New Global.System.Windows.Forms.TextBox()
        Me.lblHint = New Global.System.Windows.Forms.Label()
        Me.commandPanel.SuspendLayout()
        Me.feedbackPanel.SuspendLayout()
        Me.SuspendLayout()
        ' refreshTimer
        Me.refreshTimer.Interval = 100
        ' lblTitle
        Me.lblTitle.Font = New Global.System.Drawing.Font("Segoe UI", 15.0!, Global.System.Drawing.FontStyle.Bold)
        Me.lblTitle.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTitle.Location = New Global.System.Drawing.Point(18, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Global.System.Drawing.Size(180, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "X-axis motion"
        Me.Controls.Add(Me.lblTitle)
        ' lblStatus
        Me.lblStatus.AccessibleName = "lblStatus"
        Me.lblStatus.ForeColor = Global.System.Drawing.Color.FromArgb(82, 107, 125)
        Me.lblStatus.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatus.Location = New Global.System.Drawing.Point(20, 42)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New Global.System.Drawing.Size(178, 22)
        Me.lblStatus.TabIndex = 1
        Me.lblStatus.Text = "Disconnected"
        Me.Controls.Add(Me.lblStatus)
        ' btnConnect
        Me.btnConnect.BackColor = Global.System.Drawing.Color.FromArgb(220, 233, 240)
        Me.btnConnect.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnConnect.FlatAppearance.BorderSize = 0
        Me.btnConnect.UseVisualStyleBackColor = False
        Me.btnConnect.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnConnect.ForeColor = Global.System.Drawing.Color.FromArgb(24, 54, 72)
        Me.btnConnect.Location = New Global.System.Drawing.Point(202, 20)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New Global.System.Drawing.Size(106, 34)
        Me.btnConnect.TabIndex = 2
        Me.btnConnect.Text = "Connect"
        Me.Controls.Add(Me.btnConnect)
        ' btnSubscribe
        Me.btnSubscribe.BackColor = Global.System.Drawing.Color.FromArgb(220, 233, 240)
        Me.btnSubscribe.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnSubscribe.FlatAppearance.BorderSize = 0
        Me.btnSubscribe.Enabled = False
        Me.btnSubscribe.UseVisualStyleBackColor = False
        Me.btnSubscribe.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnSubscribe.ForeColor = Global.System.Drawing.Color.FromArgb(24, 54, 72)
        Me.btnSubscribe.Location = New Global.System.Drawing.Point(318, 20)
        Me.btnSubscribe.Name = "btnSubscribe"
        Me.btnSubscribe.Size = New Global.System.Drawing.Size(112, 34)
        Me.btnSubscribe.TabIndex = 3
        Me.btnSubscribe.Text = "Subscribe"
        Me.Controls.Add(Me.btnSubscribe)
        ' btnRequest
        Me.btnRequest.BackColor = Global.System.Drawing.Color.FromArgb(220, 233, 240)
        Me.btnRequest.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnRequest.FlatAppearance.BorderSize = 0
        Me.btnRequest.Enabled = False
        Me.btnRequest.UseVisualStyleBackColor = False
        Me.btnRequest.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnRequest.ForeColor = Global.System.Drawing.Color.FromArgb(24, 54, 72)
        Me.btnRequest.Location = New Global.System.Drawing.Point(440, 20)
        Me.btnRequest.Name = "btnRequest"
        Me.btnRequest.Size = New Global.System.Drawing.Size(112, 34)
        Me.btnRequest.TabIndex = 4
        Me.btnRequest.Text = "Request"
        Me.Controls.Add(Me.btnRequest)
        ' btnDisconnect
        Me.btnDisconnect.BackColor = Global.System.Drawing.Color.FromArgb(220, 233, 240)
        Me.btnDisconnect.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnDisconnect.FlatAppearance.BorderSize = 0
        Me.btnDisconnect.Enabled = False
        Me.btnDisconnect.UseVisualStyleBackColor = False
        Me.btnDisconnect.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnDisconnect.ForeColor = Global.System.Drawing.Color.FromArgb(24, 54, 72)
        Me.btnDisconnect.Location = New Global.System.Drawing.Point(562, 20)
        Me.btnDisconnect.Name = "btnDisconnect"
        Me.btnDisconnect.Size = New Global.System.Drawing.Size(122, 34)
        Me.btnDisconnect.TabIndex = 5
        Me.btnDisconnect.Text = "Disconnect"
        Me.Controls.Add(Me.btnDisconnect)
        ' commandPanel
        Me.commandPanel.BackColor = Global.System.Drawing.Color.FromArgb(255, 255, 255)
        Me.commandPanel.Location = New Global.System.Drawing.Point(20, 76)
        Me.commandPanel.Name = "commandPanel"
        Me.commandPanel.Size = New Global.System.Drawing.Size(664, 122)
        Me.commandPanel.TabIndex = 6
        Me.Controls.Add(Me.commandPanel)
        ' lblCommand
        Me.lblCommand.Font = New Global.System.Drawing.Font("Segoe UI", 12.0!, Global.System.Drawing.FontStyle.Bold)
        Me.lblCommand.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblCommand.Location = New Global.System.Drawing.Point(16, 10)
        Me.lblCommand.Name = "lblCommand"
        Me.lblCommand.Size = New Global.System.Drawing.Size(206, 27)
        Me.lblCommand.TabIndex = 0
        Me.lblCommand.Text = "Command"
        Me.commandPanel.Controls.Add(Me.lblCommand)
        ' lblCommandTopic
        Me.lblCommandTopic.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.lblCommandTopic.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.lblCommandTopic.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblCommandTopic.Location = New Global.System.Drawing.Point(18, 39)
        Me.lblCommandTopic.Name = "lblCommandTopic"
        Me.lblCommandTopic.Size = New Global.System.Drawing.Size(178, 23)
        Me.lblCommandTopic.TabIndex = 1
        Me.lblCommandTopic.Text = "motion/x/cmd"
        Me.commandPanel.Controls.Add(Me.lblCommandTopic)
        ' lblMove
        Me.lblMove.ForeColor = Global.System.Drawing.Color.FromArgb(82, 107, 125)
        Me.lblMove.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblMove.Location = New Global.System.Drawing.Point(279, 17)
        Me.lblMove.Name = "lblMove"
        Me.lblMove.Size = New Global.System.Drawing.Size(90, 36)
        Me.lblMove.TabIndex = 2
        Me.lblMove.Text = "Move to"
        Me.commandPanel.Controls.Add(Me.lblMove)
        ' txtTarget
        Me.txtTarget.AccessibleName = "txtTarget"
        Me.txtTarget.Location = New Global.System.Drawing.Point(366, 22)
        Me.txtTarget.Name = "txtTarget"
        Me.txtTarget.Size = New Global.System.Drawing.Size(132, 26)
        Me.txtTarget.TabIndex = 3
        Me.txtTarget.Text = "100"
        Me.commandPanel.Controls.Add(Me.txtTarget)
        ' btnPublish
        Me.btnPublish.BackColor = Global.System.Drawing.Color.FromArgb(18, 100, 87)
        Me.btnPublish.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnPublish.FlatAppearance.BorderSize = 0
        Me.btnPublish.Enabled = False
        Me.btnPublish.UseVisualStyleBackColor = False
        Me.btnPublish.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnPublish.ForeColor = Global.System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnPublish.Location = New Global.System.Drawing.Point(520, 17)
        Me.btnPublish.Name = "btnPublish"
        Me.btnPublish.Size = New Global.System.Drawing.Size(126, 34)
        Me.btnPublish.TabIndex = 5
        Me.btnPublish.Text = "Publish"
        Me.commandPanel.Controls.Add(Me.btnPublish)
        ' lblCommandId
        Me.lblCommandId.ForeColor = Global.System.Drawing.Color.FromArgb(82, 107, 125)
        Me.lblCommandId.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblCommandId.Location = New Global.System.Drawing.Point(18, 74)
        Me.lblCommandId.Name = "lblCommandId"
        Me.lblCommandId.Size = New Global.System.Drawing.Size(156, 26)
        Me.lblCommandId.TabIndex = 6
        Me.lblCommandId.Text = "Command ID"
        Me.commandPanel.Controls.Add(Me.lblCommandId)
        ' txtCommandId
        Me.txtCommandId.AccessibleName = "txtCommandId"
        Me.txtCommandId.BackColor = Global.System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtCommandId.BorderStyle = Global.System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCommandId.ReadOnly = True
        Me.txtCommandId.TabStop = False
        Me.txtCommandId.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.txtCommandId.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.txtCommandId.Location = New Global.System.Drawing.Point(187, 74)
        Me.txtCommandId.Name = "txtCommandId"
        Me.txtCommandId.Size = New Global.System.Drawing.Size(459, 26)
        Me.txtCommandId.TabIndex = 7
        Me.commandPanel.Controls.Add(Me.txtCommandId)
        ' feedbackPanel
        Me.feedbackPanel.BackColor = Global.System.Drawing.Color.FromArgb(255, 255, 255)
        Me.feedbackPanel.Location = New Global.System.Drawing.Point(20, 210)
        Me.feedbackPanel.Name = "feedbackPanel"
        Me.feedbackPanel.Size = New Global.System.Drawing.Size(664, 212)
        Me.feedbackPanel.TabIndex = 7
        Me.Controls.Add(Me.feedbackPanel)
        ' lblLatest
        Me.lblLatest.Font = New Global.System.Drawing.Font("Segoe UI", 12.0!, Global.System.Drawing.FontStyle.Bold)
        Me.lblLatest.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblLatest.Location = New Global.System.Drawing.Point(16, 16)
        Me.lblLatest.Name = "lblLatest"
        Me.lblLatest.Size = New Global.System.Drawing.Size(171, 30)
        Me.lblLatest.TabIndex = 0
        Me.lblLatest.Text = "Latest values"
        Me.feedbackPanel.Controls.Add(Me.lblLatest)
        ' lblMatch
        Me.lblMatch.AccessibleName = "lblMatch"
        Me.lblMatch.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.lblMatch.ForeColor = Global.System.Drawing.Color.FromArgb(18, 100, 87)
        Me.lblMatch.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblMatch.Location = New Global.System.Drawing.Point(187, 17)
        Me.lblMatch.Name = "lblMatch"
        Me.lblMatch.Size = New Global.System.Drawing.Size(173, 30)
        Me.lblMatch.TabIndex = 1
        Me.lblMatch.Text = "No result"
        Me.feedbackPanel.Controls.Add(Me.lblMatch)
        ' chkAutoRead
        Me.chkAutoRead.Checked = True
        Me.chkAutoRead.CheckState = Global.System.Windows.Forms.CheckState.Checked
        Me.chkAutoRead.Location = New Global.System.Drawing.Point(385, 17)
        Me.chkAutoRead.Name = "chkAutoRead"
        Me.chkAutoRead.Size = New Global.System.Drawing.Size(118, 30)
        Me.chkAutoRead.TabIndex = 2
        Me.chkAutoRead.Text = "Auto read"
        Me.feedbackPanel.Controls.Add(Me.chkAutoRead)
        ' btnRead
        Me.btnRead.BackColor = Global.System.Drawing.Color.FromArgb(220, 233, 240)
        Me.btnRead.FlatStyle = Global.System.Windows.Forms.FlatStyle.Flat
        Me.btnRead.FlatAppearance.BorderSize = 0
        Me.btnRead.Enabled = False
        Me.btnRead.UseVisualStyleBackColor = False
        Me.btnRead.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!, Global.System.Drawing.FontStyle.Bold)
        Me.btnRead.ForeColor = Global.System.Drawing.Color.FromArgb(24, 54, 72)
        Me.btnRead.Location = New Global.System.Drawing.Point(520, 15)
        Me.btnRead.Name = "btnRead"
        Me.btnRead.Size = New Global.System.Drawing.Size(126, 34)
        Me.btnRead.TabIndex = 3
        Me.btnRead.Text = "Read"
        Me.feedbackPanel.Controls.Add(Me.btnRead)
        ' lblState
        Me.lblState.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.lblState.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.lblState.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblState.Location = New Global.System.Drawing.Point(18, 61)
        Me.lblState.Name = "lblState"
        Me.lblState.Size = New Global.System.Drawing.Size(168, 24)
        Me.lblState.TabIndex = 5
        Me.lblState.Text = "motion/x/state"
        Me.feedbackPanel.Controls.Add(Me.lblState)
        ' txtState
        Me.txtState.AccessibleName = "txtState"
        Me.txtState.BackColor = Global.System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtState.BorderStyle = Global.System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtState.ReadOnly = True
        Me.txtState.TabStop = False
        Me.txtState.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.txtState.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.txtState.Location = New Global.System.Drawing.Point(187, 61)
        Me.txtState.Name = "txtState"
        Me.txtState.Size = New Global.System.Drawing.Size(459, 26)
        Me.txtState.TabIndex = 6
        Me.feedbackPanel.Controls.Add(Me.txtState)
        ' lblPosition
        Me.lblPosition.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.lblPosition.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.lblPosition.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPosition.Location = New Global.System.Drawing.Point(18, 97)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New Global.System.Drawing.Size(168, 24)
        Me.lblPosition.TabIndex = 7
        Me.lblPosition.Text = "motion/x/position"
        Me.feedbackPanel.Controls.Add(Me.lblPosition)
        ' txtPosition
        Me.txtPosition.AccessibleName = "txtPosition"
        Me.txtPosition.BackColor = Global.System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtPosition.BorderStyle = Global.System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPosition.ReadOnly = True
        Me.txtPosition.TabStop = False
        Me.txtPosition.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.txtPosition.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.txtPosition.Location = New Global.System.Drawing.Point(187, 97)
        Me.txtPosition.Name = "txtPosition"
        Me.txtPosition.Size = New Global.System.Drawing.Size(459, 26)
        Me.txtPosition.TabIndex = 8
        Me.feedbackPanel.Controls.Add(Me.txtPosition)
        ' lblResult
        Me.lblResult.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.lblResult.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.lblResult.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblResult.Location = New Global.System.Drawing.Point(18, 133)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New Global.System.Drawing.Size(168, 24)
        Me.lblResult.TabIndex = 9
        Me.lblResult.Text = "motion/x/result"
        Me.feedbackPanel.Controls.Add(Me.lblResult)
        ' txtResult
        Me.txtResult.AccessibleName = "txtResult"
        Me.txtResult.BackColor = Global.System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtResult.BorderStyle = Global.System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtResult.ReadOnly = True
        Me.txtResult.TabStop = False
        Me.txtResult.Font = New Global.System.Drawing.Font("Consolas", 10.0!)
        Me.txtResult.ForeColor = Global.System.Drawing.Color.FromArgb(36, 72, 102)
        Me.txtResult.Location = New Global.System.Drawing.Point(187, 133)
        Me.txtResult.Multiline = True
        Me.txtResult.Name = "txtResult"
        Me.txtResult.Size = New Global.System.Drawing.Size(459, 59)
        Me.txtResult.TabIndex = 10
        Me.feedbackPanel.Controls.Add(Me.txtResult)
        ' lblHint
        Me.lblHint.ForeColor = Global.System.Drawing.Color.FromArgb(82, 107, 125)
        Me.lblHint.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        Me.lblHint.AutoEllipsis = True
        Me.lblHint.Location = New Global.System.Drawing.Point(20, 432)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New Global.System.Drawing.Size(665, 30)
        Me.lblHint.TabIndex = 8
        Me.lblHint.Text = "Start CSharpServiceApp, then connect and subscribe."
        Me.Controls.Add(Me.lblHint)
        Me.AutoScaleDimensions = New Global.System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.ClientSize = New Global.System.Drawing.Size(704, 474)
        Me.Font = New Global.System.Drawing.Font("Segoe UI", 10.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RealLink2 VB.NET Demo"
        Me.commandPanel.ResumeLayout(False)
        Me.commandPanel.PerformLayout()
        Me.feedbackPanel.ResumeLayout(False)
        Me.feedbackPanel.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents refreshTimer As Global.System.Windows.Forms.Timer
    Friend WithEvents lblTitle As Global.System.Windows.Forms.Label
    Friend WithEvents lblStatus As Global.System.Windows.Forms.Label
    Friend WithEvents btnConnect As Global.System.Windows.Forms.Button
    Friend WithEvents btnSubscribe As Global.System.Windows.Forms.Button
    Friend WithEvents btnRequest As Global.System.Windows.Forms.Button
    Friend WithEvents btnDisconnect As Global.System.Windows.Forms.Button
    Friend WithEvents commandPanel As Global.System.Windows.Forms.Panel
    Friend WithEvents lblCommand As Global.System.Windows.Forms.Label
    Friend WithEvents lblCommandTopic As Global.System.Windows.Forms.Label
    Friend WithEvents lblMove As Global.System.Windows.Forms.Label
    Friend WithEvents txtTarget As Global.System.Windows.Forms.TextBox
    Friend WithEvents btnPublish As Global.System.Windows.Forms.Button
    Friend WithEvents lblCommandId As Global.System.Windows.Forms.Label
    Friend WithEvents txtCommandId As Global.System.Windows.Forms.TextBox
    Friend WithEvents feedbackPanel As Global.System.Windows.Forms.Panel
    Friend WithEvents lblLatest As Global.System.Windows.Forms.Label
    Friend WithEvents lblMatch As Global.System.Windows.Forms.Label
    Friend WithEvents chkAutoRead As Global.System.Windows.Forms.CheckBox
    Friend WithEvents btnRead As Global.System.Windows.Forms.Button
    Friend WithEvents lblState As Global.System.Windows.Forms.Label
    Friend WithEvents txtState As Global.System.Windows.Forms.TextBox
    Friend WithEvents lblPosition As Global.System.Windows.Forms.Label
    Friend WithEvents txtPosition As Global.System.Windows.Forms.TextBox
    Friend WithEvents lblResult As Global.System.Windows.Forms.Label
    Friend WithEvents txtResult As Global.System.Windows.Forms.TextBox
    Friend WithEvents lblHint As Global.System.Windows.Forms.Label
End Class
