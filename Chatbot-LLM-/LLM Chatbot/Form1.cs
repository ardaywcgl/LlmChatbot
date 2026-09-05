using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LLM_Chatbot
{
    public partial class FrmChatbot : Form
    {
        private readonly List<ChatMessage> _messages = new List<ChatMessage>();
        private readonly GeminiService _geminiService = new GeminiService();
        private bool _isBusy = false;

        public FrmChatbot()
        {
            InitializeComponent();
        }

        private void FrmChatbot_Load(object sender, EventArgs e)
        {
            InitializeData();
            LoadApiKey();
            AppendWelcomeMessage();
        }

        private void InitializeData()
        {
            // Modelleri yükle
            cmbModels.DisplayMember = "DisplayName";
            cmbModels.ValueMember = "ModelId";
            var models = GeminiService.GetAvailableModels();
            foreach (var model in models)
            {
                cmbModels.Items.Add(model);
            }
            if (cmbModels.Items.Count > 0)
            {
                cmbModels.SelectedIndex = 0;
            }

            // Sistem Rollerini yükle
            cmbPersonas.DisplayMember = "Name";
            var personas = GeminiService.GetPersonaPresets();
            foreach (var persona in personas)
            {
                cmbPersonas.Items.Add(persona);
            }
            if (cmbPersonas.Items.Count > 0)
            {
                cmbPersonas.SelectedIndex = 0;
            }

            UpdateStatus(true, "🟢 Hazır");
            UpdateMessageCount();
        }

        private void LoadApiKey()
        {
            // 1. Ortam değişkeninden kontrol et
            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
            {
                _geminiService.ApiKey = envKey.Trim();
                btnApiKey.Text = "🔑 API Key ✔";
                return;
            }

            // 2. Proje ayarlarından kontrol et
            try
            {
                string savedKey = Properties.Settings.Default.ApiKey;
                if (!string.IsNullOrWhiteSpace(savedKey))
                {
                    _geminiService.ApiKey = savedKey.Trim();
                    btnApiKey.Text = "🔑 API Key ✔";
                    return;
                }
            }
            catch
            {
                // Ayarlar erişim hatası yok sayılır
            }

            btnApiKey.Text = "🔑 API Key (Yok)";
        }

        private void AppendWelcomeMessage()
        {
            AppendSystemMessage("Google Gemini LLM Chatbot'a hoş geldiniz!\n" +
                                "• Sohbet etmek için mesajınızı yazıp Enter'a basabilirsiniz.\n" +
                                "• Yeni satıra geçmek için Shift + Enter tuşlarını kullanın.\n" +
                                "• Başlamadan önce üstteki 'API Key' butonundan Gemini API anahtarınızı tanımlamayı unutmayın.");
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string userText = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(userText))
                return;

            // API Key kontrolü
            if (string.IsNullOrWhiteSpace(_geminiService.ApiKey))
            {
                DialogResult dr = MessageBox.Show(
                    "Google Gemini API Anahtarınız tanımlı değil!\n\nŞimdi bir API Anahtarı girmek ister misiniz?",
                    "API Anahtarı Gerekli",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dr == DialogResult.Yes)
                {
                    ShowApiKeyDialog();
                }

                if (string.IsNullOrWhiteSpace(_geminiService.ApiKey))
                {
                    return;
                }
            }

            // UI Temizliği ve Kullanıcı Mesajını Ekle
            txtMessage.Clear();
            var userMessage = new ChatMessage(MessageRole.User, userText);
            _messages.Add(userMessage);
            AppendChatMessage(userMessage);
            UpdateMessageCount();

            SetBusyState(true);

            try
            {
                string botReply = await _geminiService.GenerateResponseAsync(_messages);

                var botMessage = new ChatMessage(MessageRole.Model, botReply);
                _messages.Add(botMessage);
                AppendChatMessage(botMessage, _geminiService.ModelId);
                UpdateMessageCount();
                UpdateStatus(true, "🟢 Hazır");
            }
            catch (Exception ex)
            {
                AppendErrorMessage("Hata: " + ex.Message);
                UpdateStatus(false, "🔴 Hata Oluştu");
            }
            finally
            {
                SetBusyState(false);
                txtMessage.Focus();
            }
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        private void SetBusyState(bool isBusy)
        {
            _isBusy = isBusy;
            btnSend.Enabled = !isBusy;
            txtMessage.ReadOnly = isBusy;
            btnClearChat.Enabled = !isBusy;
            btnExportChat.Enabled = !isBusy;

            if (isBusy)
            {
                btnSend.Text = "⏳ Bekleyin";
                btnSend.BackColor = Color.FromArgb(88, 91, 112);
                UpdateStatus(true, "⏳ Gemini yanıt oluşturuyor...");
            }
            else
            {
                btnSend.Text = "GÖNDER ➤";
                btnSend.BackColor = Color.FromArgb(137, 180, 250);
            }
        }

        private void UpdateStatus(bool isOk, string text)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = isOk ? Color.FromArgb(166, 227, 161) : Color.FromArgb(243, 139, 168);
        }

        private void UpdateMessageCount()
        {
            int count = _messages.Count;
            lblMessageCount.Text = string.Format("💬 {0} Mesaj", count);
        }

        private void AppendChatMessage(ChatMessage message, string modelId = "")
        {
            string timeStr = message.Timestamp.ToString("HH:mm:ss");
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            if (message.Role == MessageRole.User)
            {
                // Kullanıcı Başlığı (Mavi / Cyan)
                rtbChat.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                rtbChat.SelectionColor = Color.FromArgb(137, 180, 250);
                rtbChat.AppendText(string.Format("\n[{0}] {1}:\n", timeStr, message.GetRoleDisplayName()));

                // Kullanıcı Mesajı
                rtbChat.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
                rtbChat.SelectionColor = Color.FromArgb(205, 214, 244);
                rtbChat.AppendText(message.Content + "\n");
            }
            else if (message.Role == MessageRole.Model)
            {
                // Bot Başlığı (Yeşil)
                rtbChat.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                rtbChat.SelectionColor = Color.FromArgb(166, 227, 161);
                rtbChat.AppendText(string.Format("\n[{0}] {1}:\n", timeStr, message.GetRoleDisplayName(modelId)));

                // Bot Mesajı
                rtbChat.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
                rtbChat.SelectionColor = Color.FromArgb(245, 245, 245);
                rtbChat.AppendText(message.Content + "\n");
            }

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void AppendSystemMessage(string content)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            rtbChat.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            rtbChat.SelectionColor = Color.FromArgb(249, 226, 175);
            rtbChat.AppendText("ℹ️ " + content + "\n\n");

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void AppendErrorMessage(string content)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            rtbChat.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            rtbChat.SelectionColor = Color.FromArgb(243, 139, 168);
            rtbChat.AppendText("\n⚠️ " + content + "\n\n");

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void btnApiKey_Click(object sender, EventArgs e)
        {
            ShowApiKeyDialog();
        }

        private void ShowApiKeyDialog()
        {
            using (var dlg = new ApiKeyDialog(_geminiService.ApiKey))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _geminiService.ApiKey = dlg.ApiKey;
                    btnApiKey.Text = !string.IsNullOrWhiteSpace(dlg.ApiKey) ? "🔑 API Key ✔" : "🔑 API Key (Yok)";

                    try
                    {
                        Properties.Settings.Default.ApiKey = dlg.ApiKey;
                        Properties.Settings.Default.Save();
                    }
                    catch { }

                    AppendSystemMessage("Google Gemini API Anahtarı başarıyla güncellendi.");
                    UpdateStatus(true, "🟢 Hazır");
                }
            }
        }

        private void cmbModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cmbModels.SelectedItem as GeminiModelInfo;
            if (selected != null)
            {
                _geminiService.ModelId = selected.ModelId;
                lblActiveModel.Text = string.Format("🤖 Model: {0}", selected.ModelId);
            }
        }

        private void cmbPersonas_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cmbPersonas.SelectedItem as PersonaPreset;
            if (selected != null)
            {
                _geminiService.SystemInstruction = selected.Instruction;
            }
        }

        private void btnClearChat_Click(object sender, EventArgs e)
        {
            if (_messages.Count == 0 && string.IsNullOrEmpty(rtbChat.Text))
                return;

            DialogResult dr = MessageBox.Show(
                "Mevcut sohbet geçmişi ve model hafızası temizlensin mi?",
                "Sohbeti Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                _messages.Clear();
                rtbChat.Clear();
                UpdateMessageCount();
                AppendWelcomeMessage();
                UpdateStatus(true, "🟢 Hazır (Sohbet Sıfırlandı)");
            }
        }

        private void btnExportChat_Click(object sender, EventArgs e)
        {
            if (_messages.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak mesaj geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Sohbet Geçmişini Kaydet";
                sfd.Filter = "Markdown Dosyası (*.md)|*.md|Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
                sfd.FileName = string.Format("Gemini_Sohbet_{0}.md", DateTime.Now.ToString("yyyyMMdd_HHmmss"));

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine(string.Format("# 🤖 Gemini AI Chatbot Sohbet Geçmişi"));
                        sb.AppendLine(string.Format("- **Tarih:** {0}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")));
                        sb.AppendLine(string.Format("- **Model:** {0}", _geminiService.ModelId));
                        sb.AppendLine(string.Format("- **Toplam Mesaj:** {0}", _messages.Count));
                        sb.AppendLine();
                        sb.AppendLine("---");
                        sb.AppendLine();

                        foreach (var msg in _messages)
                        {
                            string roleTag = msg.Role == MessageRole.User ? "🧑 **Sen**" : string.Format("🤖 **Gemini ({0})**", _geminiService.ModelId);
                            sb.AppendLine(string.Format("### {0} *[{1}]*", roleTag, msg.Timestamp.ToString("HH:mm:ss")));
                            sb.AppendLine();
                            sb.AppendLine(msg.Content);
                            sb.AppendLine();
                            sb.AppendLine("---");
                            sb.AppendLine();
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi:\n" + sfd.FileName, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void menuCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rtbChat.SelectedText))
            {
                Clipboard.SetText(rtbChat.SelectedText);
            }
        }

        private void menuSelectAll_Click(object sender, EventArgs e)
        {
            rtbChat.SelectAll();
        }
    }
}
