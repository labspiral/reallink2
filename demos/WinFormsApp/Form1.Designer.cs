namespace WinFormsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnPublish = new System.Windows.Forms.Button();
            this.btnReadValue = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnPublishResponse = new System.Windows.Forms.Button();
            this.logSplit = new System.Windows.Forms.SplitContainer();
            this.logLabel = new System.Windows.Forms.Label();
            this.payloadLabel = new System.Windows.Forms.Label();
            this.payloadText = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.logSplit)).BeginInit();
            this.logSplit.Panel1.SuspendLayout();
            this.logSplit.Panel2.SuspendLayout();
            this.logSplit.SuspendLayout();
            this.SuspendLayout();
            //
            // refreshTimer
            //
            this.refreshTimer.Interval = 100;
            this.refreshTimer.Tick += new System.EventHandler(this.RefreshMessages);
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(12, 12);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(136, 32);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.ConnectClicked);
            //
            // btnDisconnect
            //
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(12, 50);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(136, 32);
            this.btnDisconnect.TabIndex = 1;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.DisconnectClicked);
            //
            // btnPublish
            //
            this.btnPublish.Enabled = false;
            this.btnPublish.Location = new System.Drawing.Point(12, 88);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(136, 32);
            this.btnPublish.TabIndex = 2;
            this.btnPublish.Text = "Write value";
            this.btnPublish.UseVisualStyleBackColor = true;
            this.btnPublish.Click += new System.EventHandler(this.PublishClicked);
            //
            // btnReadValue
            //
            this.btnReadValue.Location = new System.Drawing.Point(12, 126);
            this.btnReadValue.Name = "btnReadValue";
            this.btnReadValue.Size = new System.Drawing.Size(136, 32);
            this.btnReadValue.TabIndex = 3;
            this.btnReadValue.Text = "Read value";
            this.btnReadValue.UseVisualStyleBackColor = true;
            this.btnReadValue.Click += new System.EventHandler(this.ReadClicked);
            //
            // listBox1
            //
            this.listBox1.FormattingEnabled = true;
            this.listBox1.AccessibleName = "Message log";
            this.listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.IntegralHeight = false;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Name = "listBox1";
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.ShowSelectedMessage);
            //
            // btnPublishResponse
            //
            this.btnPublishResponse.Enabled = false;
            this.btnPublishResponse.Location = new System.Drawing.Point(12, 164);
            this.btnPublishResponse.Name = "btnPublishResponse";
            this.btnPublishResponse.Size = new System.Drawing.Size(136, 32);
            this.btnPublishResponse.TabIndex = 4;
            this.btnPublishResponse.Text = "Request WPF";
            this.btnPublishResponse.UseVisualStyleBackColor = true;
            this.btnPublishResponse.Click += new System.EventHandler(this.RequestClicked);
            //
            // logSplit
            //
            this.logSplit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.logSplit.Location = new System.Drawing.Point(160, 12);
            this.logSplit.Name = "logSplit";
            this.logSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.logSplit.Panel1.Controls.Add(this.listBox1);
            this.logSplit.Panel1.Controls.Add(this.logLabel);
            this.logSplit.Panel2.Controls.Add(this.payloadText);
            this.logSplit.Panel2.Controls.Add(this.payloadLabel);
            this.logSplit.Size = new System.Drawing.Size(668, 526);
            this.logSplit.Panel1MinSize = 100;
            this.logSplit.Panel2MinSize = 92;
            this.logSplit.SplitterDistance = 320;
            this.logSplit.TabIndex = 4;
            //
            // logLabel
            //
            this.logLabel.Name = "logLabel";
            this.logLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.logLabel.Height = 24;
            this.logLabel.Text = "Message log";
            this.logLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // payloadLabel
            //
            this.payloadLabel.Name = "payloadLabel";
            this.payloadLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.payloadLabel.Height = 24;
            this.payloadLabel.Text = "Selected message";
            this.payloadLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // payloadText
            //
            this.payloadText.AccessibleName = "Selected message";
            this.payloadText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.payloadText.Font = new System.Drawing.Font("Consolas", 10F);
            this.payloadText.Multiline = true;
            this.payloadText.Name = "payloadText";
            this.payloadText.ReadOnly = true;
            this.payloadText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.payloadText.TabIndex = 0;
            this.payloadText.Text = "Select a log entry to inspect its message.";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.logSplit);
            this.Controls.Add(this.btnPublishResponse);
            this.Controls.Add(this.btnReadValue);
            this.Controls.Add(this.btnPublish);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnConnect);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(570, 360);
            this.Name = "Form1";
            this.Text = "RealLink2 WinForms Demo";
            this.logSplit.Panel1.ResumeLayout(false);
            this.logSplit.Panel2.ResumeLayout(false);
            this.logSplit.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logSplit)).EndInit();
            this.logSplit.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.Button btnReadValue;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnPublishResponse;
        private System.Windows.Forms.SplitContainer logSplit;
        private System.Windows.Forms.Label logLabel;
        private System.Windows.Forms.Label payloadLabel;
        private System.Windows.Forms.TextBox payloadText;
    }
}
