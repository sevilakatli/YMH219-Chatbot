using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;

        public Form1()
        {
            InitializeComponent();
            KontrolleriHazirla();
            AdacayiTemasiniUygula();

            // API anahtarını ortam değişkeninden alır (koda gömülmez)
            string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "BURAYA_API_ANAHTARINI_YAZ";
            _chatServisi = new ChatServisi(
                apiKey: apiKey,
                model: "gemini-2.5-flash",
                sistemTalimati: "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir sohbet asistanısın."
            );
        }

        private void KontrolleriHazirla()
        {
            Text = "YMH219 - LLM Sohbet Botu";
            Size = new Size(720, 520);
            StartPosition = FormStartPosition.CenterScreen;

            if (Controls["rtbSohbet"] is not RichTextBox)
            {
                var rtb = new RichTextBox
                {
                    Name = "rtbSohbet",
                    Location = new Point(16, 16),
                    Size = new Size(672, 370),
                    ReadOnly = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10f)
                };
                Controls.Add(rtb);
            }

            if (Controls["txtMesaj"] is not TextBox)
            {
                var txt = new TextBox
                {
                    Name = "txtMesaj",
                    Location = new Point(16, 398),
                    Size = new Size(562, 32),
                    Font = new Font("Segoe UI", 10.5f)
                };
                txt.KeyDown += async (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter && !e.Shift)
                    {
                        e.SuppressKeyPress = true;
                        await MesajGonderIslemiAsync();
                    }
                };
                Controls.Add(txt);
            }

            if (Controls["btnGonder"] is not Button)
            {
                var btn = new Button
                {
                    Name = "btnGonder",
                    Text = "Gönder",
                    Location = new Point(588, 397),
                    Size = new Size(100, 34),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold)
                };
                btn.Click += async (s, e) => await MesajGonderIslemiAsync();
                Controls.Add(btn);
            }

            if (Controls["lblDurum"] is not Label)
            {
                var lbl = new Label
                {
                    Name = "lblDurum",
                    Text = "Hazır",
                    Location = new Point(16, 442),
                    Size = new Size(672, 24),
                    Font = new Font("Segoe UI", 9f)
                };
                Controls.Add(lbl);
            }
        }

        private void AdacayiTemasiniUygula()
        {
            Color formBg = Color.FromArgb(236, 242, 236);
            Color chatBg = Color.FromArgb(252, 253, 250);
            Color textFg = Color.FromArgb(28, 42, 32);
            Color inputBg = Color.White;
            Color btnBg = Color.FromArgb(46, 125, 87);
            Color btnFg = Color.White;
            Color statusFg = Color.FromArgb(55, 82, 64);

            BackColor = formBg;

            if (Controls["rtbSohbet"] is RichTextBox rtb)
            {
                rtb.BackColor = chatBg;
                rtb.ForeColor = textFg;
            }
            if (Controls["txtMesaj"] is TextBox txt)
            {
                txt.BackColor = inputBg;
                txt.ForeColor = textFg;
            }
            if (Controls["btnGonder"] is Button btn)
            {
                btn.BackColor = btnBg;
                btn.ForeColor = btnFg;
                btn.FlatAppearance.BorderSize = 0;
            }
            if (Controls["lblDurum"] is Label lbl)
            {
                lbl.ForeColor = statusFg;
            }
        }

        private async Task MesajGonderIslemiAsync()
        {
            if (Controls["txtMesaj"] is not TextBox txt ||
                Controls["rtbSohbet"] is not RichTextBox rtb ||
                Controls["btnGonder"] is not Button btn ||
                Controls["lblDurum"] is not Label lbl)
                return;

            string mesaj = txt.Text.Trim();
            if (string.IsNullOrEmpty(mesaj))
                return;

            if (mesaj.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                _chatServisi.GecmisiTemizle();
                rtb.Clear();
                txt.Clear();
                lbl.Text = "Sohbet geçmişi temizlendi.";
                return;
            }

            txt.Clear();
            btn.Enabled = false;
            lbl.Text = "Yanıt bekleniyor...";

            rtb.AppendText($"Sen: {mesaj}{Environment.NewLine}{Environment.NewLine}");

            string yanit = await _chatServisi.MesajGonderAsync(mesaj);

            rtb.AppendText($"Bot: {yanit}{Environment.NewLine}----------------------------------------{Environment.NewLine}");
            rtb.ScrollToCaret();

            lbl.Text = "Hazır";
            btn.Enabled = true;
            txt.Focus();
        }
    }
}