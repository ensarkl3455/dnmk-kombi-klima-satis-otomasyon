using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class OneriSikayetAdminForm : Form
    {
        private DataGridView _dgv;
        private ComboBox _cmbDurum;
        private TextBox _txtNot;
        private int _seciliId;

        public OneriSikayetAdminForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Öneri & Şikayet Yönetimi", 1160, 660);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Öneri, Şikayet ve Parça Talepleri", "Bayilerden gelen destek taleplerini inceleyin ve yanıtlayın."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var rightCard = new ModernPanel { Dock = DockStyle.Right, Width = 352, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(rightCard);

            int y = 18;
            rightCard.Controls.Add(ThemeHelper.CreateLabel("Bildirim Durumu", 16, y));
            _cmbDurum = new ComboBox { Location = new Point(16, y + 20), Width = 308, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbDurum.Items.AddRange(new object[] { "Yeni", "İncelendi", "Çözüldü", "Arşivlendi" });
            _cmbDurum.SelectedIndex = 0;
            rightCard.Controls.Add(_cmbDurum); y += 56;

            rightCard.Controls.Add(ThemeHelper.CreateLabel("Yönetici Yanıtı / Notu", 16, y));
            _txtNot = new TextBox { Location = new Point(16, y + 20), Size = new Size(308, 150), Multiline = true, BorderStyle = BorderStyle.FixedSingle };
            rightCard.Controls.Add(_txtNot); y += 184;

            var btnKaydet = ThemeHelper.CreateButton("Durumu Güncelle", ThemeHelper.Success, ThemeHelper.SuccessDark, 308, 40, 9);
            btnKaydet.Location = new Point(16, y);
            btnKaydet.Click += (s, e) =>
            {
                if (_seciliId <= 0)
                {
                    MessageBox.Show("Lütfen güncellemek için bir bildirim seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_OneriSikayet_Guncelle",
                        DbHelper.Param("@Id", _seciliId),
                        DbHelper.Param("@Durum", _cmbDurum.SelectedItem?.ToString() ?? "İncelendi"),
                        DbHelper.Param("@YoneticiNotu", _txtNot.Text.Trim()));
                    LoadData();
                    MessageBox.Show("Bildirim güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            rightCard.Controls.Add(btnKaydet); y += 48;

            var btnSil = ThemeHelper.CreateButton("Bildirimi Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 308, 40, 9);
            btnSil.Location = new Point(16, y);
            btnSil.Click += (s, e) =>
            {
                if (_seciliId <= 0)
                {
                    MessageBox.Show("Lütfen silmek için bir bildirim seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Seçili bildirimi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_OneriSikayet_Sil", DbHelper.Param("@Id", _seciliId));
                    _seciliId = 0;
                    _txtNot.Clear();
                    LoadData();
                    MessageBox.Show("Bildirim silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            rightCard.Controls.Add(btnSil);

            var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 14, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            _dgv.SelectionChanged += (s, e) =>
            {
                if (_dgv.CurrentRow == null) return;
                _seciliId = ThemeHelper.SafeInt(_dgv.CurrentRow.Cells["Id"].Value);
                string durum = _dgv.CurrentRow.Cells["Durum"].Value?.ToString() ?? "Yeni";
                _cmbDurum.SelectedItem = _cmbDurum.Items.Contains(durum) ? durum : "Yeni";
                _txtNot.Text = _dgv.CurrentRow.Cells["YoneticiNotu"].Value?.ToString() ?? "";
            };
            wrap.Controls.Add(_dgv);
            body.Controls.Add(wrap); wrap.BringToFront();
        }

        private void LoadData()
        {
            try
            {
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_OneriSikayet_Listele");
                if (_dgv.Rows.Count == 0) { _seciliId = 0; _txtNot.Clear(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bildirimler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
