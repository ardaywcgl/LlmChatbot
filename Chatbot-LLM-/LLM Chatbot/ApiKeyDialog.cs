using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace LLM_Chatbot
{
    public class ApiKeyDialog : Form
    {
        private TextBox txtApiKey;
        private CheckBox chkShowKey;
        private Button btnSave;
        private Button btnCancel;
        private LinkLabel lnkGetApiKey;
        private Label lblHeader;
        private Label lblDescription;

        public string ApiKey
        {
            get { return txtApiKey != null ? txtApiKey.Text.Trim() : string.Empty; }
            set { if (txtApiKey != null) txtApiKey.Text = value; }
        }

        public ApiKeyDialog(string currentApiKey = "")
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(currentApiKey))
            {
                txtApiKey.Text = currentApiKey;
            }
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.lblDescription = new Label();
            this.txtApiKey = new TextBox();
            this.chkShowKey = new CheckBox();
            this.lnkGetApiKey = new LinkLabel();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form Properties
            this.Text = "Google Gemini API Anahtarı Yapılandırması";
            this.Size = new Size(520, 290);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 24, 37);
            this.ForeColor = Color.FromArgb(205, 214, 244);
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);

            // lblHeader
            this.lblHeader.Text = "🔑 Google Gemini API Anahtarı";
            this.lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.FromArgb(137, 180, 250);
            this.lblHeader.Location = new Point(20, 18);
            this.lblHeader.Size = new Size(460, 30);

            // lblDescription
            this.lblDescription.Text = "Gemini modellerini kullanabilmek için Google AI Studio üzerinden aldığınız API anahtarını aşağıya yapıştırın:";
            this.lblDescription.ForeColor = Color.FromArgb(186, 194, 222);
            this.lblDescription.Location = new Point(22, 52);
            this.lblDescription.Size = new Size(460, 40);

            // txtApiKey
            this.txtApiKey.Location = new Point(24, 98);
            this.txtApiKey.Size = new Size(456, 29);
            this.txtApiKey.UseSystemPasswordChar = true;
            this.txtApiKey.BackColor = Color.FromArgb(49, 50, 68);
            this.txtApiKey.ForeColor = Color.FromArgb(205, 214, 244);
            this.txtApiKey.BorderStyle = BorderStyle.FixedSingle;
            this.txtApiKey.Font = new Font("Consolas", 10.5F);

            // chkShowKey
            this.chkShowKey.Text = "Anahtarı Göster";
            this.chkShowKey.Location = new Point(24, 134);
            this.chkShowKey.Size = new Size(150, 24);
            this.chkShowKey.ForeColor = Color.FromArgb(166, 173, 200);
            this.chkShowKey.CheckedChanged += (s, e) =>
            {
                txtApiKey.UseSystemPasswordChar = !chkShowKey.Checked;
            };

            // lnkGetApiKey
            this.lnkGetApiKey.Text = "🔗 Ücretsiz Gemini API Anahtarı Al (Google AI Studio)";
            this.lnkGetApiKey.LinkColor = Color.FromArgb(137, 180, 250);
            this.lnkGetApiKey.ActiveLinkColor = Color.FromArgb(180, 190, 254);
            this.lnkGetApiKey.VisitedLinkColor = Color.FromArgb(137, 180, 250);
            this.lnkGetApiKey.Location = new Point(20, 168);
            this.lnkGetApiKey.Size = new Size(460, 25);
            this.lnkGetApiKey.LinkClicked += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo("https://aistudio.google.com/app/apikey") { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tarayıcı açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // btnSave
            this.btnSave.Text = "💾 Kaydet";
            this.btnSave.Location = new Point(276, 205);
            this.btnSave.Size = new Size(100, 34);
            this.btnSave.BackColor = Color.FromArgb(137, 180, 250);
            this.btnSave.ForeColor = Color.FromArgb(17, 17, 27);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtApiKey.Text))
                {
                    MessageBox.Show("Lütfen geçerli bir API anahtarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            // btnCancel
            this.btnCancel.Text = "İptal";
            this.btnCancel.Location = new Point(384, 205);
            this.btnCancel.Size = new Size(96, 34);
            this.btnCancel.BackColor = Color.FromArgb(49, 50, 68);
            this.btnCancel.ForeColor = Color.FromArgb(205, 214, 244);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtApiKey);
            this.Controls.Add(this.chkShowKey);
            this.Controls.Add(this.lnkGetApiKey);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
