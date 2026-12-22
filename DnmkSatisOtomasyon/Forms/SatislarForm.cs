using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class SatislarForm : Form
    {
        private DataGridView _dgv, _dgvPos;
        private TextBox _txtArama, _txtId, _txtFaturaNo;
        private ComboBox _cmbSiparis, _cmbMusteri, _cmbOdemeTuru, _cmbOdemeDurumu;
        private NumericUpDown _numTutar, _numIndirim;

        public SatislarForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Satışlar & Ödeme Kayıtları", 1220, 700);
            InitializeUi();
            LoadLookups();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Satışlar, Faturalar ve Sanal POS İşlemleri", "Satış faturalarını ve kredi kartı ödeme geçmişini yönetin."));

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            Controls.Add(tabs); tabs.BringToFront();

            var tabSatis = new TabPage("Satış Faturaları") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            var tabPos = new TabPage("Sanal POS İşlem Kayıtları") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            tabs.TabPages.Add(tabSatis);
            tabs.TabPages.Add(tabPos);

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 52, FillColor = Color.White, CornerRadius = 12 };
            tabSatis.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Fatura / Sipariş / Müşteri Ara:", 16, 16));
            _txtArama = new TextBox { Location = new Point(248, 13), Width = 240, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);
            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(502, 9);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 368, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            tabSatis.Controls.Add(formCard);

            int y = 14;
            formCard.Controls.Add(ThemeHelper.CreateLabel("Satış ID", 16, y));
            _txtId = new TextBox { Location = new Point(16, y + 18), Width = 318, ReadOnly = true, BackColor = ThemeHelper.CanvasBg, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtId); y += 48;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Fatura No *", 16, y));
            _txtFaturaNo = new TextBox { Location = new Point(16, y + 18), Width = 318, Text = "FTR-2026-" + DateTime.Now.ToString("HHmmss"), BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtFaturaNo); y += 48;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Sipariş *", 16, y));
            _cmbSiparis = new ComboBox { Location = new Point(16, y + 18), Width = 318, DropDownStyle = ComboBoxStyle.DropDownList };
            formCard.Controls.Add(_cmbSiparis); y += 48;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Müşteri / Bayi *", 16, y));
            _cmbMusteri = new ComboBox { Location = new Point(16, y + 18), Width = 318, DropDownStyle = ComboBoxStyle.DropDownList };
            formCard.Controls.Add(_cmbMusteri); y += 48;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Satış Tutarı (₺) / İndirim (₺)", 16, y));
            _numTutar = new NumericUpDown { Location = new Point(16, y + 18), Width = 154, Minimum = 0, Maximum = 5000000, DecimalPlaces = 2 };
            _numIndirim = new NumericUpDown { Location = new Point(180, y + 18), Width = 154, Minimum = 0, Maximum = 5000000, DecimalPlaces = 2 };
            formCard.Controls.AddRange(new Control[] { _numTutar, _numIndirim }); y += 50;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Ödeme Türü / Ödeme Durumu", 16, y));
            _cmbOdemeTuru = new ComboBox { Location = new Point(16, y + 18), Width = 154, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOdemeTuru.Items.AddRange(new object[] { "Sanal POS", "Havale / EFT", "Nakit" });
            _cmbOdemeTuru.SelectedIndex = 0;
            _cmbOdemeDurumu = new ComboBox { Location = new Point(180, y + 18), Width = 154, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOdemeDurumu.Items.AddRange(new object[] { "Ödendi", "Bekliyor", "İptal", "İade" });
            _cmbOdemeDurumu.SelectedIndex = 0;
            formCard.Controls.AddRange(new Control[] { _cmbOdemeTuru, _cmbOdemeDurumu }); y += 58;

            var btnEkle = ThemeHelper.CreateButton("Fatura Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 154, 40, 9);
            btnEkle.Location = new Point(16, y); btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 154, 40, 9);
            btnGuncelle.Location = new Point(180, y); btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            var btnIptal = ThemeHelper.CreateButton("Faturayı İptal Et", ThemeHelper.Danger, ThemeHelper.DangerDark, 154, 40, 9);
            btnIptal.Location = new Point(16, y); btnIptal.Click += BtnFaturaIptal_Click;
            formCard.Controls.Add(btnIptal);

            var btnYeni = ThemeHelper.CreateButton("Yeni Fatura No", ThemeHelper.Slate, ThemeHelper.SlateDark, 154, 40, 9);
            btnYeni.Location = new Point(180, y); btnYeni.Click += (s, e) => { _txtId.Clear(); _txtFaturaNo.Text = "FTR-2026-" + DateTime.Now.ToString("HHmmss"); };
            formCard.Controls.Add(btnYeni); y += 50;

            formCard.Controls.Add(new Label
            {
                Text = "Not: Mali kayıt bütünlüğü gereği kesilmiş faturalar silinmez; iptal veya iade durumuna alınır.",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8F),
                ForeColor = ThemeHelper.TextMuted,
                Location = new Point(16, y),
                Size = new Size(318, 34)
            });

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 14, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            _dgv.SelectionChanged += (s, e) =>
            {
                if (_dgv.CurrentRow == null) return;
                var r = _dgv.CurrentRow;
                _txtId.Text = r.Cells["Id"].Value?.ToString() ?? "";
                _txtFaturaNo.Text = r.Cells["FaturaNo"].Value?.ToString() ?? "";
                int sipId = ThemeHelper.SafeInt(r.Cells["SiparisId"].Value);
                if (sipId > 0) _cmbSiparis.SelectedValue = sipId;
                int musId = ThemeHelper.SafeInt(r.Cells["MusteriId"].Value);
                if (musId > 0) _cmbMusteri.SelectedValue = musId;
                ThemeHelper.SetNumericSafe(_numTutar, r.Cells["SatisTutari"].Value);
                ThemeHelper.SetNumericSafe(_numIndirim, r.Cells["IndirimTutari"].Value);
                string ot = r.Cells["OdemeTuru"].Value?.ToString() ?? "Sanal POS";
                _cmbOdemeTuru.SelectedItem = _cmbOdemeTuru.Items.Contains(ot) ? ot : "Sanal POS";
                string od = r.Cells["OdemeDurumu"].Value?.ToString() ?? "Ödendi";
                _cmbOdemeDurumu.SelectedItem = _cmbOdemeDurumu.Items.Contains(od) ? od : "Ödendi";
            };
            gridWrap.Controls.Add(_dgv);
            tabSatis.Controls.Add(gridWrap); gridWrap.BringToFront();

            _dgvPos = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvPos);
            tabPos.Controls.Add(_dgvPos);
        }

        private void LoadLookups()
        {
            try
            {
                _cmbSiparis.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Siparis_Listele");
                _cmbSiparis.DisplayMember = "SiparisNo"; _cmbSiparis.ValueMember = "Id";

                _cmbMusteri.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Musteri_Listele");
                _cmbMusteri.DisplayMember = "AdSoyad"; _cmbMusteri.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Satis_Listele", DbHelper.Param("@Arama", _txtArama.Text.Trim()));
                _dgvPos.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_SanalPosLog_Listele");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış kayıtları yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtFaturaNo.Text))
            {
                MessageBox.Show("Fatura numarası boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cmbSiparis.SelectedValue == null || _cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Sipariş ve müşteri seçilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Satis_Ekle",
                    DbHelper.Param("@FaturaNo", _txtFaturaNo.Text.Trim()),
                    DbHelper.Param("@SiparisId", _cmbSiparis.SelectedValue),
                    DbHelper.Param("@MusteriId", _cmbMusteri.SelectedValue),
                    DbHelper.Param("@SatisTutari", _numTutar.Value),
                    DbHelper.Param("@IndirimTutari", _numIndirim.Value),
                    DbHelper.Param("@OdemeTuru", _cmbOdemeTuru.SelectedItem?.ToString() ?? "Sanal POS"),
                    DbHelper.Param("@OdemeDurumu", _cmbOdemeDurumu.SelectedItem?.ToString() ?? "Ödendi"));
                LoadData();
                MessageBox.Show("Satış faturası kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu fatura numarası zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için bir satış kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Satis_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@SatisTutari", _numTutar.Value),
                    DbHelper.Param("@IndirimTutari", _numIndirim.Value),
                    DbHelper.Param("@OdemeTuru", _cmbOdemeTuru.SelectedItem?.ToString() ?? "Sanal POS"),
                    DbHelper.Param("@OdemeDurumu", _cmbOdemeDurumu.SelectedItem?.ToString() ?? "Ödendi"));
                LoadData();
                MessageBox.Show("Satış kaydı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFaturaIptal_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen iptal etmek için bir satış faturası seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Seçili satış faturasını 'İptal' durumuna almak istiyor musunuz?\n(Fatura kaydı arşivde korunur, fiziksel olarak silinmez.)", "Fatura İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Satis_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@SatisTutari", _numTutar.Value),
                    DbHelper.Param("@IndirimTutari", _numIndirim.Value),
                    DbHelper.Param("@OdemeTuru", _cmbOdemeTuru.SelectedItem?.ToString() ?? "Sanal POS"),
                    DbHelper.Param("@OdemeDurumu", "İptal"));
                LoadData();
                MessageBox.Show("Satış faturası 'İptal' durumuna alındı ve kayıt arşivde korundu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
