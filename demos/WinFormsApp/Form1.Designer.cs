namespace WinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnSubscribe = new System.Windows.Forms.Button();
            this.btnRequest = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.commandPanel = new System.Windows.Forms.Panel();
            this.lblCommand = new System.Windows.Forms.Label();
            this.lblCommandTopic = new System.Windows.Forms.Label();
            this.lblMove = new System.Windows.Forms.Label();
            this.txtTarget = new System.Windows.Forms.TextBox();
            this.btnPublish = new System.Windows.Forms.Button();
            this.lblCommandId = new System.Windows.Forms.Label();
            this.txtCommandId = new System.Windows.Forms.TextBox();
            this.feedbackPanel = new System.Windows.Forms.Panel();
            this.lblLatest = new System.Windows.Forms.Label();
            this.lblMatch = new System.Windows.Forms.Label();
            this.chkAutoRead = new System.Windows.Forms.CheckBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.lblState = new System.Windows.Forms.Label();
            this.txtState = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.commandPanel.SuspendLayout();
            this.feedbackPanel.SuspendLayout();
            this.SuspendLayout();
            // refreshTimer
            this.refreshTimer.Interval = 100;
            this.refreshTimer.Tick += new System.EventHandler(this.RefreshTick);
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.0F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "X-axis motion";
            this.Controls.Add(this.lblTitle);
            // lblStatus
            this.lblStatus.AccessibleName = "lblStatus";
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(82, 107, 125);
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Location = new System.Drawing.Point(20, 42);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(178, 22);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Disconnected";
            this.Controls.Add(this.lblStatus);
            // btnConnect
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(220, 233, 240);
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.btnConnect.Location = new System.Drawing.Point(202, 20);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(106, 34);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new System.EventHandler(this.ConnectClicked);
            this.Controls.Add(this.btnConnect);
            // btnSubscribe
            this.btnSubscribe.BackColor = System.Drawing.Color.FromArgb(220, 233, 240);
            this.btnSubscribe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubscribe.FlatAppearance.BorderSize = 0;
            this.btnSubscribe.Enabled = false;
            this.btnSubscribe.UseVisualStyleBackColor = false;
            this.btnSubscribe.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnSubscribe.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.btnSubscribe.Location = new System.Drawing.Point(318, 20);
            this.btnSubscribe.Name = "btnSubscribe";
            this.btnSubscribe.Size = new System.Drawing.Size(112, 34);
            this.btnSubscribe.TabIndex = 3;
            this.btnSubscribe.Text = "Subscribe";
            this.btnSubscribe.Click += new System.EventHandler(this.SubscribeClicked);
            this.Controls.Add(this.btnSubscribe);
            // btnRequest
            this.btnRequest.BackColor = System.Drawing.Color.FromArgb(220, 233, 240);
            this.btnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequest.FlatAppearance.BorderSize = 0;
            this.btnRequest.Enabled = false;
            this.btnRequest.UseVisualStyleBackColor = false;
            this.btnRequest.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnRequest.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.btnRequest.Location = new System.Drawing.Point(440, 20);
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Size = new System.Drawing.Size(112, 34);
            this.btnRequest.TabIndex = 4;
            this.btnRequest.Text = "Request";
            this.btnRequest.Click += new System.EventHandler(this.RequestClicked);
            this.Controls.Add(this.btnRequest);
            // btnDisconnect
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(220, 233, 240);
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.btnDisconnect.Location = new System.Drawing.Point(562, 20);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(122, 34);
            this.btnDisconnect.TabIndex = 5;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.Click += new System.EventHandler(this.DisconnectClicked);
            this.Controls.Add(this.btnDisconnect);
            // commandPanel
            this.commandPanel.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.commandPanel.Location = new System.Drawing.Point(20, 76);
            this.commandPanel.Name = "commandPanel";
            this.commandPanel.Size = new System.Drawing.Size(664, 122);
            this.commandPanel.TabIndex = 6;
            this.Controls.Add(this.commandPanel);
            // lblCommand
            this.lblCommand.Font = new System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold);
            this.lblCommand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCommand.Location = new System.Drawing.Point(16, 10);
            this.lblCommand.Name = "lblCommand";
            this.lblCommand.Size = new System.Drawing.Size(206, 27);
            this.lblCommand.TabIndex = 0;
            this.lblCommand.Text = "Command";
            this.commandPanel.Controls.Add(this.lblCommand);
            // lblCommandTopic
            this.lblCommandTopic.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.lblCommandTopic.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.lblCommandTopic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCommandTopic.Location = new System.Drawing.Point(18, 39);
            this.lblCommandTopic.Name = "lblCommandTopic";
            this.lblCommandTopic.Size = new System.Drawing.Size(178, 23);
            this.lblCommandTopic.TabIndex = 1;
            this.lblCommandTopic.Text = "motion/x/cmd";
            this.commandPanel.Controls.Add(this.lblCommandTopic);
            // lblMove
            this.lblMove.ForeColor = System.Drawing.Color.FromArgb(82, 107, 125);
            this.lblMove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMove.Location = new System.Drawing.Point(279, 17);
            this.lblMove.Name = "lblMove";
            this.lblMove.Size = new System.Drawing.Size(90, 36);
            this.lblMove.TabIndex = 2;
            this.lblMove.Text = "Move to";
            this.commandPanel.Controls.Add(this.lblMove);
            // txtTarget
            this.txtTarget.AccessibleName = "txtTarget";
            this.txtTarget.Location = new System.Drawing.Point(366, 22);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new System.Drawing.Size(132, 26);
            this.txtTarget.TabIndex = 3;
            this.txtTarget.Text = "100";
            this.commandPanel.Controls.Add(this.txtTarget);
            // btnPublish
            this.btnPublish.BackColor = System.Drawing.Color.FromArgb(18, 100, 87);
            this.btnPublish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublish.FlatAppearance.BorderSize = 0;
            this.btnPublish.Enabled = false;
            this.btnPublish.UseVisualStyleBackColor = false;
            this.btnPublish.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnPublish.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPublish.Location = new System.Drawing.Point(520, 17);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(126, 34);
            this.btnPublish.TabIndex = 5;
            this.btnPublish.Text = "Publish";
            this.btnPublish.Click += new System.EventHandler(this.PublishClicked);
            this.commandPanel.Controls.Add(this.btnPublish);
            // lblCommandId
            this.lblCommandId.ForeColor = System.Drawing.Color.FromArgb(82, 107, 125);
            this.lblCommandId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCommandId.Location = new System.Drawing.Point(18, 74);
            this.lblCommandId.Name = "lblCommandId";
            this.lblCommandId.Size = new System.Drawing.Size(156, 26);
            this.lblCommandId.TabIndex = 6;
            this.lblCommandId.Text = "Command ID";
            this.commandPanel.Controls.Add(this.lblCommandId);
            // txtCommandId
            this.txtCommandId.AccessibleName = "txtCommandId";
            this.txtCommandId.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtCommandId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCommandId.ReadOnly = true;
            this.txtCommandId.TabStop = false;
            this.txtCommandId.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.txtCommandId.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.txtCommandId.Location = new System.Drawing.Point(187, 74);
            this.txtCommandId.Name = "txtCommandId";
            this.txtCommandId.Size = new System.Drawing.Size(459, 26);
            this.txtCommandId.TabIndex = 7;
            this.commandPanel.Controls.Add(this.txtCommandId);
            // feedbackPanel
            this.feedbackPanel.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.feedbackPanel.Location = new System.Drawing.Point(20, 210);
            this.feedbackPanel.Name = "feedbackPanel";
            this.feedbackPanel.Size = new System.Drawing.Size(664, 212);
            this.feedbackPanel.TabIndex = 7;
            this.Controls.Add(this.feedbackPanel);
            // lblLatest
            this.lblLatest.Font = new System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold);
            this.lblLatest.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLatest.Location = new System.Drawing.Point(16, 16);
            this.lblLatest.Name = "lblLatest";
            this.lblLatest.Size = new System.Drawing.Size(171, 30);
            this.lblLatest.TabIndex = 0;
            this.lblLatest.Text = "Latest values";
            this.feedbackPanel.Controls.Add(this.lblLatest);
            // lblMatch
            this.lblMatch.AccessibleName = "lblMatch";
            this.lblMatch.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.lblMatch.ForeColor = System.Drawing.Color.FromArgb(18, 100, 87);
            this.lblMatch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMatch.Location = new System.Drawing.Point(187, 17);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(173, 30);
            this.lblMatch.TabIndex = 1;
            this.lblMatch.Text = "No result";
            this.feedbackPanel.Controls.Add(this.lblMatch);
            // chkAutoRead
            this.chkAutoRead.Checked = true;
            this.chkAutoRead.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRead.Location = new System.Drawing.Point(385, 17);
            this.chkAutoRead.Name = "chkAutoRead";
            this.chkAutoRead.Size = new System.Drawing.Size(118, 30);
            this.chkAutoRead.TabIndex = 2;
            this.chkAutoRead.Text = "Auto read";
            this.feedbackPanel.Controls.Add(this.chkAutoRead);
            // btnRead
            this.btnRead.BackColor = System.Drawing.Color.FromArgb(220, 233, 240);
            this.btnRead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRead.FlatAppearance.BorderSize = 0;
            this.btnRead.Enabled = false;
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Font = new System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold);
            this.btnRead.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.btnRead.Location = new System.Drawing.Point(520, 15);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(126, 34);
            this.btnRead.TabIndex = 3;
            this.btnRead.Text = "Read";
            this.btnRead.Click += new System.EventHandler(this.ReadClicked);
            this.feedbackPanel.Controls.Add(this.btnRead);
            // lblState
            this.lblState.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblState.Location = new System.Drawing.Point(18, 61);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(168, 24);
            this.lblState.TabIndex = 5;
            this.lblState.Text = "motion/x/state";
            this.feedbackPanel.Controls.Add(this.lblState);
            // txtState
            this.txtState.AccessibleName = "txtState";
            this.txtState.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState.ReadOnly = true;
            this.txtState.TabStop = false;
            this.txtState.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.txtState.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.txtState.Location = new System.Drawing.Point(187, 61);
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(459, 26);
            this.txtState.TabIndex = 6;
            this.feedbackPanel.Controls.Add(this.txtState);
            // lblPosition
            this.lblPosition.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.lblPosition.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPosition.Location = new System.Drawing.Point(18, 97);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(168, 24);
            this.lblPosition.TabIndex = 7;
            this.lblPosition.Text = "motion/x/position";
            this.feedbackPanel.Controls.Add(this.lblPosition);
            // txtPosition
            this.txtPosition.AccessibleName = "txtPosition";
            this.txtPosition.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtPosition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPosition.ReadOnly = true;
            this.txtPosition.TabStop = false;
            this.txtPosition.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.txtPosition.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.txtPosition.Location = new System.Drawing.Point(187, 97);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(459, 26);
            this.txtPosition.TabIndex = 8;
            this.feedbackPanel.Controls.Add(this.txtPosition);
            // lblResult
            this.lblResult.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.Location = new System.Drawing.Point(18, 133);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(168, 24);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "motion/x/result";
            this.feedbackPanel.Controls.Add(this.lblResult);
            // txtResult
            this.txtResult.AccessibleName = "txtResult";
            this.txtResult.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtResult.ReadOnly = true;
            this.txtResult.TabStop = false;
            this.txtResult.Font = new System.Drawing.Font("Consolas", 10.0F);
            this.txtResult.ForeColor = System.Drawing.Color.FromArgb(36, 72, 102);
            this.txtResult.Location = new System.Drawing.Point(187, 133);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(459, 59);
            this.txtResult.TabIndex = 10;
            this.feedbackPanel.Controls.Add(this.txtResult);
            // lblHint
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(82, 107, 125);
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.AutoEllipsis = true;
            this.lblHint.Location = new System.Drawing.Point(20, 432);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(665, 30);
            this.lblHint.TabIndex = 8;
            this.lblHint.Text = "Start CSharpServiceApp, then connect and subscribe.";
            this.Controls.Add(this.lblHint);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96.0F, 96.0F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(704, 474);
            this.Font = new System.Drawing.Font("Segoe UI", 10.0F);
            this.ForeColor = System.Drawing.Color.FromArgb(24, 54, 72);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RealLink2 WinForms Demo";
            this.commandPanel.ResumeLayout(false);
            this.commandPanel.PerformLayout();
            this.feedbackPanel.ResumeLayout(false);
            this.feedbackPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnSubscribe;
        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Panel commandPanel;
        private System.Windows.Forms.Label lblCommand;
        private System.Windows.Forms.Label lblCommandTopic;
        private System.Windows.Forms.Label lblMove;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.Label lblCommandId;
        private System.Windows.Forms.TextBox txtCommandId;
        private System.Windows.Forms.Panel feedbackPanel;
        private System.Windows.Forms.Label lblLatest;
        private System.Windows.Forms.Label lblMatch;
        private System.Windows.Forms.CheckBox chkAutoRead;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label lblHint;
    }
}
