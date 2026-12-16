using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;
        private readonly RichTextBox _rtb;
        private readonly TextBox _txt;
        private readonly Button _btn;
        private readonly Button _btnTemizle;
        private readonly Label _lbl;

        // Tema 3: Sage Green / Pastel
        private readonly Color _bgForm = Color.FromArgb(241, 246, 242);
        private readonly Color _bgSohbet = Color.FromArgb(252, 254, 252);
        private readonly Color _bgKutu = Color.White;
        private readonly Color _yaziAna = Color.FromArgb(30, 46, 36);
        private readonly Color _yaziDurum = Color.FromArgb(88, 112, 96);
        private readonly Color _vurguYesil = Color.FromArgb(72, 133, 98);
        private readonly Color _vurguYazi = Color.White;
        private readonly Color _ikincilButon = Color.FromArgb(218, 232, 222);

        public Form1()
        {
            InitializeComponent();

            Text = "YMH219 - LLM Sohbet Botu";
            Size = new Size(760, 540);
            MinimumSize = new Size(520, 380);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgForm;
            ForeColor = _yaziAna;
            Font = new Font("Segoe UI", 10f);

            _chatServisi = new ChatServisi();

            _rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = _bgSohbet,
                ForeColor = _yaziAna,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5f),
                Margin = new Padding(12, 12, 12, 8)
            };

            _txt = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = _bgKutu,
                ForeColor = _yaziAna,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "Mesajınızı yazın ve Gönder'e basın..."
            };
            _txt.KeyDown += Txt_KeyDown;

            _btn = new Button
            {
                Text = "Gönder",
                Width = 105,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = _vurguYesil,
                ForeColor = _vurguYazi,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 0, 0, 0)
            };
            _btn.FlatAppearance.BorderSize = 0;
            _btn.Click += async (s, e) => await MesajGonderAsync();

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Width = 85,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = _ikincilButon,
                ForeColor = _yaziAna,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 0, 0, 0)
            };
            _btnTemizle.FlatAppearance.BorderSize = 0;
            _btnTemizle.Click += BtnTemizle_Click;

            var altPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0)
            };
            altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            altPanel.Controls.Add(_txt, 0, 0);
            altPanel.Controls.Add(_btn, 1, 0);
            altPanel.Controls.Add(_btnTemizle, 2, 0);

            _lbl = new Label
            {
                Text = _chatServisi.ApiAnahtariVarMi() ? "Hazır" : "GROQ_API_KEY tanımlı değil",
                Dock = DockStyle.Fill,
                ForeColor = _yaziDurum,
                Font = new Font("Segoe UI", 9f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var anaLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12),
                BackColor = _bgForm
            };
            anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            anaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            anaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));

            anaLayout.Controls.Add(_rtb, 0, 0);
            anaLayout.Controls.Add(altPanel, 0, 1);
            anaLayout.Controls.Add(_lbl, 0, 2);

            Controls.Add(anaLayout);

            Shown += (s, e) => _txt.Focus();
            FormClosed += (s, e) => _chatServisi.Dispose();
        }

        private async void Txt_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            _rtb.Clear();
            _txt.Clear();
            _lbl.Text = "Sohbet geçmişi temizlendi.";
            _txt.Focus();
        }

        private async Task MesajGonderAsync()
        {
            string mesaj = _txt.Text.Trim();
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                return;
            }

            _txt.Clear();
            _btn.Enabled = false;
            _btnTemizle.Enabled = false;
            _lbl.Text = "Yanıt bekleniyor...";

            _rtb.AppendText($"Sen: {mesaj}{Environment.NewLine}{Environment.NewLine}");
            _rtb.ScrollToCaret();

            string yanit = await _chatServisi.MesajGonderAsync(mesaj);

            _rtb.AppendText($"Bot: {yanit}{Environment.NewLine}----------------------------------------{Environment.NewLine}");
            _rtb.ScrollToCaret();

            _lbl.Text = "Hazır";
            _btn.Enabled = true;
            _btnTemizle.Enabled = true;
            _txt.Focus();
        }
    }
}