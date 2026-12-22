using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class IskontoForm : Form
    {
        private DataGridView _dgvKat, _dgvUrun;
        private ComboBox _cmbMusteriKat, _cmbKat, _cmbMusteriUrun, _cmbUrun;
        private NumericUpDown _numKatOran, _numUrunOran;

        public IskontoForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — İskonto Yönetimi", 1180, 680);
            InitializeUi();
            LoadLookups();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Kurumsal İskonto Yönetimi", "Bayilere özel kategori ve ürün bazlı indirim oranlarını tanımlayın."));

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            Controls.Add(tabs); tabs.BringToFront();

            var tabKat = new TabPage("Bayiye Özel Kategori İskontoları") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            var tabUrun = new TabPage("Bayiye Özel Ürün İskontoları") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            tabs.TabPages.Add(tabKat);
            tabs.TabPages.Add(tabUrun);

            var topKat = new ModernPanel { Dock = DockStyle.Top, Height = 66, FillColor = Color.White, CornerRadius = 12, AutoScroll = true };
            tabKat.Controls.Add(topKat);
            topKat.Controls.Add(ThemeHelper.CreateLabel("Bayi:", 14, 22));
            _cmbMusteriKat = new ComboBox { Location = new Point(54, 18), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            topKat.Controls.Add(_cmbMusteriKat);
            topKat.Controls.Add(ThemeHelper.CreateLabel("Kategori:", 264, 22));
            _cmbKat = new ComboBox { Location = new Point(332, 18), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            topKat.Controls.Add(_cmbKat);
            topKat.Controls.Add(ThemeHelper.CreateLabel("Oran (%):", 552, 22));
            _numKatOran = new NumericUpDown { Location = new Point(628, 18), Width = 68, Minimum = 1, Maximum = 90, Value = 10 };
            topKat.Controls.Add(_numKatOran);
            var btnKaydetKat = ThemeHelper.CreateButton("Tanımla / Güncelle", ThemeHelper.Success, ThemeHelper.SuccessDark, 152, 36, 8);
            btnKaydetKat.Location = new Point(708, 13);
            btnKaydetKat.Click += (s, e) =>
            {
                if (_cmbMusteriKat.SelectedValue == null || _cmbKat.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bayi ve kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_KullaniciKategoriIskonto_Kaydet",
                        DbHelper.Param("@MusteriId", _cmbMusteriKat.SelectedValue),
                        DbHelper.Param("@KategoriId", _cmbKat.SelectedValue),
                        DbHelper.Param("@IskontoOrani", (int)_numKatOran.Value));
                    LoadData();
                    MessageBox.Show("Kategori iskontosu kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            topKat.Controls.Add(btnKaydetKat);
            var btnSilKat = ThemeHelper.CreateButton("Seçiliyi Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 110, 36, 8);
            btnSilKat.Location = new Point(870, 13);
            btnSilKat.Click += (s, e) =>
            {
                if (_dgvKat.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silmek için listeden bir iskonto kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Seçili kategori iskontosunu silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_KullaniciKategoriIskonto_Sil", DbHelper.Param("@Id", ThemeHelper.SafeInt(_dgvKat.CurrentRow.Cells["Id"].Value)));
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            topKat.Controls.Add(btnSilKat);

            var wrapKat = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgvKat = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvKat);
            wrapKat.Controls.Add(_dgvKat);
            tabKat.Controls.Add(wrapKat); wrapKat.BringToFront();

            var topUrun = new ModernPanel { Dock = DockStyle.Top, Height = 66, FillColor = Color.White, CornerRadius = 12, AutoScroll = true };
            tabUrun.Controls.Add(topUrun);
            topUrun.Controls.Add(ThemeHelper.CreateLabel("Bayi:", 14, 22));
            _cmbMusteriUrun = new ComboBox { Location = new Point(54, 18), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            topUrun.Controls.Add(_cmbMusteriUrun);
            topUrun.Controls.Add(ThemeHelper.CreateLabel("Ürün:", 264, 22));
            _cmbUrun = new ComboBox { Location = new Point(312, 18), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            topUrun.Controls.Add(_cmbUrun);
            topUrun.Controls.Add(ThemeHelper.CreateLabel("Oran (%):", 552, 22));
            _numUrunOran = new NumericUpDown { Location = new Point(628, 18), Width = 68, Minimum = 1, Maximum = 90, Value = 15 };
            topUrun.Controls.Add(_numUrunOran);
            var btnKaydetUrun = ThemeHelper.CreateButton("Tanımla / Güncelle", ThemeHelper.Success, ThemeHelper.SuccessDark, 152, 36, 8);
            btnKaydetUrun.Location = new Point(708, 13);
            btnKaydetUrun.Click += (s, e) =>
            {
                if (_cmbMusteriUrun.SelectedValue == null || _cmbUrun.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bayi ve ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_KullaniciUrunIskonto_Kaydet",
                        DbHelper.Param("@MusteriId", _cmbMusteriUrun.SelectedValue),
                        DbHelper.Param("@UrunId", _cmbUrun.SelectedValue),
                        DbHelper.Param("@IskontoOrani", (int)_numUrunOran.Value));
                    LoadData();
                    MessageBox.Show("Ürün iskontosu kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            topUrun.Controls.Add(btnKaydetUrun);
            var btnSilUrun = ThemeHelper.CreateButton("Seçiliyi Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 110, 36, 8);
            btnSilUrun.Location = new Point(870, 13);
            btnSilUrun.Click += (s, e) =>
            {
                if (_dgvUrun.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silmek için listeden bir iskonto kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Seçili ürün iskontosunu silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_KullaniciUrunIskonto_Sil", DbHelper.Param("@Id", ThemeHelper.SafeInt(_dgvUrun.CurrentRow.Cells["Id"].Value)));
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            topUrun.Controls.Add(btnSilUrun);

            var wrapUrun = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgvUrun = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvUrun);
            wrapUrun.Controls.Add(_dgvUrun);
            tabUrun.Controls.Add(wrapUrun); wrapUrun.BringToFront();
        }

        private void LoadLookups()
        {
            try
            {
                var dtMus1 = DbHelper.ExecuteStoredProcedureTable("sp_Musteri_Listele");
                _cmbMusteriKat.DataSource = dtMus1; _cmbMusteriKat.DisplayMember = "AdSoyad"; _cmbMusteriKat.ValueMember = "Id";

                var dtMus2 = DbHelper.ExecuteStoredProcedureTable("sp_Musteri_Listele");
                _cmbMusteriUrun.DataSource = dtMus2; _cmbMusteriUrun.DisplayMember = "AdSoyad"; _cmbMusteriUrun.ValueMember = "Id";

                _cmbKat.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Kategori_Listele");
                _cmbKat.DisplayMember = "KategoriAd"; _cmbKat.ValueMember = "Id";

                _cmbUrun.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Urun_Listele", DbHelper.Param("@SadeceAktifler", true));
                _cmbUrun.DisplayMember = "UrunAdi"; _cmbUrun.ValueMember = "Id";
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
                _dgvKat.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_KullaniciKategoriIskonto_Listele");
                _dgvUrun.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_KullaniciUrunIskonto_Listele");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İskonto kayıtları yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
