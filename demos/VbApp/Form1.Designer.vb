<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits Global.System.Windows.Forms.Form

    Private components As Global.System.ComponentModel.IContainer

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
        Me.btnConnect = New Global.System.Windows.Forms.Button()
        Me.btnDisconnect = New Global.System.Windows.Forms.Button()
        Me.btnPublish = New Global.System.Windows.Forms.Button()
        Me.btnReadValue = New Global.System.Windows.Forms.Button()
        Me.listBox1 = New Global.System.Windows.Forms.ListBox()
        Me.btnPublishResponse = New Global.System.Windows.Forms.Button()
        Me.logSplit = New Global.System.Windows.Forms.SplitContainer()
        Me.logLabel = New Global.System.Windows.Forms.Label()
        Me.payloadLabel = New Global.System.Windows.Forms.Label()
        Me.payloadText = New Global.System.Windows.Forms.TextBox()
        CType(Me.logSplit, Global.System.ComponentModel.ISupportInitialize).BeginInit()
        Me.logSplit.Panel1.SuspendLayout()
        Me.logSplit.Panel2.SuspendLayout()
        Me.logSplit.SuspendLayout()
        Me.SuspendLayout()
        '
        ' refreshTimer
        '
        Me.refreshTimer.Interval = 100
        '
        ' btnConnect
        '
        Me.btnConnect.Location = New Global.System.Drawing.Point(12, 12)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New Global.System.Drawing.Size(136, 32)
        Me.btnConnect.TabIndex = 0
        Me.btnConnect.Text = "Connect"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        ' btnDisconnect
        '
        Me.btnDisconnect.Enabled = False
        Me.btnDisconnect.Location = New Global.System.Drawing.Point(12, 50)
        Me.btnDisconnect.Name = "btnDisconnect"
        Me.btnDisconnect.Size = New Global.System.Drawing.Size(136, 32)
        Me.btnDisconnect.TabIndex = 1
        Me.btnDisconnect.Text = "Disconnect"
        Me.btnDisconnect.UseVisualStyleBackColor = True
        '
        ' btnPublish
        '
        Me.btnPublish.Enabled = False
        Me.btnPublish.Location = New Global.System.Drawing.Point(12, 88)
        Me.btnPublish.Name = "btnPublish"
        Me.btnPublish.Size = New Global.System.Drawing.Size(136, 32)
        Me.btnPublish.TabIndex = 2
        Me.btnPublish.Text = "Write value"
        Me.btnPublish.UseVisualStyleBackColor = True
        '
        ' btnReadValue
        '
        Me.btnReadValue.Location = New Global.System.Drawing.Point(12, 126)
        Me.btnReadValue.Name = "btnReadValue"
        Me.btnReadValue.Size = New Global.System.Drawing.Size(136, 32)
        Me.btnReadValue.TabIndex = 3
        Me.btnReadValue.Text = "Read value"
        Me.btnReadValue.UseVisualStyleBackColor = True
        '
        ' listBox1
        '
        Me.listBox1.FormattingEnabled = True
        Me.listBox1.AccessibleName = "Message log"
        Me.listBox1.Dock = Global.System.Windows.Forms.DockStyle.Fill
        Me.listBox1.HorizontalScrollbar = True
        Me.listBox1.IntegralHeight = False
        Me.listBox1.ItemHeight = 15
        Me.listBox1.Name = "listBox1"
        Me.listBox1.TabIndex = 0
        '
        ' btnPublishResponse
        '
        Me.btnPublishResponse.Enabled = False
        Me.btnPublishResponse.Location = New Global.System.Drawing.Point(12, 164)
        Me.btnPublishResponse.Name = "btnPublishResponse"
        Me.btnPublishResponse.Size = New Global.System.Drawing.Size(136, 32)
        Me.btnPublishResponse.TabIndex = 4
        Me.btnPublishResponse.Text = "Request WinForms"
        Me.btnPublishResponse.UseVisualStyleBackColor = True
        '
        ' logSplit
        '
        Me.logSplit.Anchor = Global.System.Windows.Forms.AnchorStyles.Top Or Global.System.Windows.Forms.AnchorStyles.Bottom Or Global.System.Windows.Forms.AnchorStyles.Left Or Global.System.Windows.Forms.AnchorStyles.Right
        Me.logSplit.Location = New Global.System.Drawing.Point(160, 12)
        Me.logSplit.Name = "logSplit"
        Me.logSplit.Orientation = Global.System.Windows.Forms.Orientation.Horizontal
        Me.logSplit.Panel1.Controls.Add(Me.listBox1)
        Me.logSplit.Panel1.Controls.Add(Me.logLabel)
        Me.logSplit.Panel2.Controls.Add(Me.payloadText)
        Me.logSplit.Panel2.Controls.Add(Me.payloadLabel)
        Me.logSplit.Size = New Global.System.Drawing.Size(668, 526)
        Me.logSplit.Panel1MinSize = 100
        Me.logSplit.Panel2MinSize = 92
        Me.logSplit.SplitterDistance = 320
        Me.logSplit.TabIndex = 4
        '
        ' logLabel
        '
        Me.logLabel.Name = "logLabel"
        Me.logLabel.Dock = Global.System.Windows.Forms.DockStyle.Top
        Me.logLabel.Height = 24
        Me.logLabel.Text = "Message log"
        Me.logLabel.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        '
        ' payloadLabel
        '
        Me.payloadLabel.Name = "payloadLabel"
        Me.payloadLabel.Dock = Global.System.Windows.Forms.DockStyle.Top
        Me.payloadLabel.Height = 24
        Me.payloadLabel.Text = "Selected message"
        Me.payloadLabel.TextAlign = Global.System.Drawing.ContentAlignment.MiddleLeft
        '
        ' payloadText
        '
        Me.payloadText.AccessibleName = "Selected message"
        Me.payloadText.Dock = Global.System.Windows.Forms.DockStyle.Fill
        Me.payloadText.Font = New Global.System.Drawing.Font("Consolas", 10F)
        Me.payloadText.Multiline = True
        Me.payloadText.Name = "payloadText"
        Me.payloadText.ReadOnly = True
        Me.payloadText.ScrollBars = Global.System.Windows.Forms.ScrollBars.Vertical
        Me.payloadText.TabIndex = 0
        Me.payloadText.Text = "Select a log entry to inspect its message."
        '
        ' Form1
        '
        Me.AutoScaleDimensions = New Global.System.Drawing.SizeF(7F, 15F)
        Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New Global.System.Drawing.Size(840, 550)
        Me.Controls.Add(Me.logSplit)
        Me.Controls.Add(Me.btnPublishResponse)
        Me.Controls.Add(Me.btnReadValue)
        Me.Controls.Add(Me.btnPublish)
        Me.Controls.Add(Me.btnDisconnect)
        Me.Controls.Add(Me.btnConnect)
        Me.Font = New Global.System.Drawing.Font("Segoe UI", 9F)
        Me.MinimumSize = New Global.System.Drawing.Size(570, 360)
        Me.Name = "Form1"
        Me.Text = "RealLink2 VB.NET Demo"
        Me.logSplit.Panel1.ResumeLayout(False)
        Me.logSplit.Panel2.ResumeLayout(False)
        Me.logSplit.Panel2.PerformLayout()
        CType(Me.logSplit, Global.System.ComponentModel.ISupportInitialize).EndInit()
        Me.logSplit.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents refreshTimer As Global.System.Windows.Forms.Timer
    Friend WithEvents btnConnect As Global.System.Windows.Forms.Button
    Friend WithEvents btnDisconnect As Global.System.Windows.Forms.Button
    Friend WithEvents btnPublish As Global.System.Windows.Forms.Button
    Friend WithEvents btnReadValue As Global.System.Windows.Forms.Button
    Friend WithEvents listBox1 As Global.System.Windows.Forms.ListBox
    Friend WithEvents btnPublishResponse As Global.System.Windows.Forms.Button
    Friend WithEvents logSplit As Global.System.Windows.Forms.SplitContainer
    Friend WithEvents logLabel As Global.System.Windows.Forms.Label
    Friend WithEvents payloadLabel As Global.System.Windows.Forms.Label
    Friend WithEvents payloadText As Global.System.Windows.Forms.TextBox
End Class
