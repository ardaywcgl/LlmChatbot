namespace LLM_Chatbot
{
    partial class FrmChatbot
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblModelTag = new System.Windows.Forms.Label();
            this.cmbModels = new System.Windows.Forms.ComboBox();
            this.lblPersonaTag = new System.Windows.Forms.Label();
            this.cmbPersonas = new System.Windows.Forms.ComboBox();
            this.btnApiKey = new System.Windows.Forms.Button();
            this.btnClearChat = new System.Windows.Forms.Button();
            this.btnExportChat = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.TableLayoutPanel();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.contextMenuChat = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMessageCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblActiveModel = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.contextMenuChat.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(27)))));
            this.pnlHeader.Controls.Add(this.btnExportChat);
            this.pnlHeader.Controls.Add(this.btnClearChat);
            this.pnlHeader.Controls.Add(this.btnApiKey);
            this.pnlHeader.Controls.Add(this.cmbPersonas);
            this.pnlHeader.Controls.Add(this.lblPersonaTag);
            this.pnlHeader.Controls.Add(this.cmbModels);
            this.pnlHeader.Controls.Add(this.lblModelTag);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlHeader.Size = new System.Drawing.Size(960, 56);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.lblAppTitle.Location = new System.Drawing.Point(12, 16);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(185, 21);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "🤖 Gemini AI Chatbot";
            // 
            // lblModelTag
            // 
            this.lblModelTag.AutoSize = true;
            this.lblModelTag.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblModelTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(173)))), ((int)(((byte)(200)))));
            this.lblModelTag.Location = new System.Drawing.Point(215, 8);
            this.lblModelTag.Name = "lblModelTag";
            this.lblModelTag.Size = new System.Drawing.Size(44, 15);
            this.lblModelTag.TabIndex = 1;
            this.lblModelTag.Text = "Model:";
            // 
            // cmbModels
            // 
            this.cmbModels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.cmbModels.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModels.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbModels.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbModels.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(214)))), ((int)(((byte)(244)))));
            this.cmbModels.FormattingEnabled = true;
            this.cmbModels.Location = new System.Drawing.Point(215, 24);
            this.cmbModels.Name = "cmbModels";
            this.cmbModels.Size = new System.Drawing.Size(220, 23);
            this.cmbModels.TabIndex = 2;
            this.cmbModels.SelectedIndexChanged += new System.EventHandler(this.cmbModels_SelectedIndexChanged);
            // 
            // lblPersonaTag
            // 
            this.lblPersonaTag.AutoSize = true;
            this.lblPersonaTag.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPersonaTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(173)))), ((int)(((byte)(200)))));
            this.lblPersonaTag.Location = new System.Drawing.Point(445, 8);
            this.lblPersonaTag.Name = "lblPersonaTag";
            this.lblPersonaTag.Size = new System.Drawing.Size(68, 15);
            this.lblPersonaTag.TabIndex = 3;
            this.lblPersonaTag.Text = "Sistem Rolü:";
            // 
            // cmbPersonas
            // 
            this.cmbPersonas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.cmbPersonas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPersonas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPersonas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(214)))), ((int)(((byte)(244)))));
            this.cmbPersonas.FormattingEnabled = true;
            this.cmbPersonas.Location = new System.Drawing.Point(445, 24);
            this.cmbPersonas.Name = "cmbPersonas";
            this.cmbPersonas.Size = new System.Drawing.Size(200, 23);
            this.cmbPersonas.TabIndex = 4;
            this.cmbPersonas.SelectedIndexChanged += new System.EventHandler(this.cmbPersonas_SelectedIndexChanged);
            // 
            // btnApiKey
            // 
            this.btnApiKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApiKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.btnApiKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApiKey.FlatAppearance.BorderSize = 0;
            this.btnApiKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApiKey.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApiKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(226)))), ((int)(((byte)(175)))));
            this.btnApiKey.Location = new System.Drawing.Point(670, 16);
            this.btnApiKey.Name = "btnApiKey";
            this.btnApiKey.Size = new System.Drawing.Size(88, 30);
            this.btnApiKey.TabIndex = 5;
            this.btnApiKey.Text = "🔑 API Key";
            this.btnApiKey.UseVisualStyleBackColor = false;
            this.btnApiKey.Click += new System.EventHandler(this.btnApiKey_Click);
            // 
            // btnClearChat
            // 
            this.btnClearChat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.btnClearChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearChat.FlatAppearance.BorderSize = 0;
            this.btnClearChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearChat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearChat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(139)))), ((int)(((byte)(168)))));
            this.btnClearChat.Location = new System.Drawing.Point(764, 16);
            this.btnClearChat.Name = "btnClearChat";
            this.btnClearChat.Size = new System.Drawing.Size(88, 30);
            this.btnClearChat.TabIndex = 6;
            this.btnClearChat.Text = "🗑️ Temizle";
            this.btnClearChat.UseVisualStyleBackColor = false;
            this.btnClearChat.Click += new System.EventHandler(this.btnClearChat_Click);
            // 
            // btnExportChat
            // 
            this.btnExportChat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.btnExportChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportChat.FlatAppearance.BorderSize = 0;
            this.btnExportChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportChat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportChat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(227)))), ((int)(((byte)(161)))));
            this.btnExportChat.Location = new System.Drawing.Point(858, 16);
            this.btnExportChat.Name = "btnExportChat";
            this.btnExportChat.Size = new System.Drawing.Size(90, 30);
            this.btnExportChat.TabIndex = 7;
            this.btnExportChat.Text = "💾 Kaydet";
            this.btnExportChat.UseVisualStyleBackColor = false;
            this.btnExportChat.Click += new System.EventHandler(this.btnExportChat_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.ColumnCount = 1;
            this.pnlMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlMain.Controls.Add(this.rtbChat, 0, 0);
            this.pnlMain.Controls.Add(this.pnlBottom, 0, 1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 56);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.RowCount = 2;
            this.pnlMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.pnlMain.Size = new System.Drawing.Size(960, 540);
            this.pnlMain.TabIndex = 1;
            // 
            // rtbChat
            // 
            this.rtbChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbChat.ContextMenuStrip = this.contextMenuChat;
            this.rtbChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbChat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(214)))), ((int)(((byte)(244)))));
            this.rtbChat.Location = new System.Drawing.Point(10, 10);
            this.rtbChat.Margin = new System.Windows.Forms.Padding(10);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbChat.Size = new System.Drawing.Size(940, 440);
            this.rtbChat.TabIndex = 0;
            this.rtbChat.Text = "";
            // 
            // contextMenuChat
            // 
            this.contextMenuChat.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCopy,
            this.menuSelectAll,
            this.toolStripSeparator1,
            this.menuClear,
            this.menuExport});
            this.contextMenuChat.Name = "contextMenuChat";
            this.contextMenuChat.Size = new System.Drawing.Size(175, 98);
            // 
            // menuCopy
            // 
            this.menuCopy.Name = "menuCopy";
            this.menuCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.menuCopy.Size = new System.Drawing.Size(174, 22);
            this.menuCopy.Text = "Kopyala";
            this.menuCopy.Click += new System.EventHandler(this.menuCopy_Click);
            // 
            // menuSelectAll
            // 
            this.menuSelectAll.Name = "menuSelectAll";
            this.menuSelectAll.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.menuSelectAll.Size = new System.Drawing.Size(174, 22);
            this.menuSelectAll.Text = "Tümünü Seç";
            this.menuSelectAll.Click += new System.EventHandler(this.menuSelectAll_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(171, 6);
            // 
            // menuClear
            // 
            this.menuClear.Name = "menuClear";
            this.menuClear.Size = new System.Drawing.Size(174, 22);
            this.menuClear.Text = "Sohbeti Temizle";
            this.menuClear.Click += new System.EventHandler(this.btnClearChat_Click);
            // 
            // menuExport
            // 
            this.menuExport.Name = "menuExport";
            this.menuExport.Size = new System.Drawing.Size(174, 22);
            this.menuExport.Text = "Dışa Aktar (.md)...";
            this.menuExport.Click += new System.EventHandler(this.btnExportChat_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(27)))));
            this.pnlBottom.Controls.Add(this.btnSend);
            this.pnlBottom.Controls.Add(this.txtMessage);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(10, 463);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(10, 3, 10, 5);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(6);
            this.pnlBottom.Size = new System.Drawing.Size(940, 72);
            this.pnlBottom.TabIndex = 1;
            // 
            // txtMessage
            // 
            this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(50)))), ((int)(((byte)(68)))));
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(214)))), ((int)(((byte)(244)))));
            this.txtMessage.Location = new System.Drawing.Point(6, 6);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.Size = new System.Drawing.Size(816, 60);
            this.txtMessage.TabIndex = 0;
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(27)))));
            this.btnSend.Location = new System.Drawing.Point(828, 6);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(106, 60);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "GÖNDER ➤";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(27)))));
            this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblMessageCount,
            this.lblActiveModel});
            this.statusStrip.Location = new System.Drawing.Point(0, 596);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(960, 24);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(227)))), ((int)(((byte)(161)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(51, 19);
            this.lblStatus.Text = "🟢 Hazır";
            // 
            // lblMessageCount
            // 
            this.lblMessageCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(194)))), ((int)(((byte)(222)))));
            this.lblMessageCount.Margin = new System.Windows.Forms.Padding(20, 3, 0, 2);
            this.lblMessageCount.Name = "lblMessageCount";
            this.lblMessageCount.Size = new System.Drawing.Size(65, 19);
            this.lblMessageCount.Text = "💬 0 Mesaj";
            // 
            // lblActiveModel
            // 
            this.lblActiveModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.lblActiveModel.Margin = new System.Windows.Forms.Padding(20, 3, 0, 2);
            this.lblActiveModel.Name = "lblActiveModel";
            this.lblActiveModel.Size = new System.Drawing.Size(148, 19);
            this.lblActiveModel.Text = "🤖 Model: gemini-2.5-flash";
            // 
            // FrmChatbot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(750, 480);
            this.Name = "FrmChatbot";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Google Gemini LLM Chatbot";
            this.Load += new System.EventHandler(this.FrmChatbot_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.contextMenuChat.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblModelTag;
        private System.Windows.Forms.ComboBox cmbModels;
        private System.Windows.Forms.Label lblPersonaTag;
        private System.Windows.Forms.ComboBox cmbPersonas;
        private System.Windows.Forms.Button btnApiKey;
        private System.Windows.Forms.Button btnClearChat;
        private System.Windows.Forms.Button btnExportChat;
        private System.Windows.Forms.TableLayoutPanel pnlMain;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblMessageCount;
        private System.Windows.Forms.ToolStripStatusLabel lblActiveModel;
        private System.Windows.Forms.ContextMenuStrip contextMenuChat;
        private System.Windows.Forms.ToolStripMenuItem menuCopy;
        private System.Windows.Forms.ToolStripMenuItem menuSelectAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuClear;
        private System.Windows.Forms.ToolStripMenuItem menuExport;
    }
}
