using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class KategorilerForm : Form
    {
        private DataGridView _dgv;
        private PictureBox _picPreview;
        private TextBox _txtArama, _txtId, _txtAd, _txtAciklama;
        private ComboBox _cmbTurFiltre, _cmbTur;
        private NumericUpDown _numIskonto;
        private string _resimYolu;
        private bool _resimSecildi;
        private bool _resimKaldirildi;
        private bool _suppressSelection;

        public KategorilerForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Kategori Yönetimi", 1160, 700);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Kategori Yönetimi", "Kombi, klima ve diğer yedek parça kategorilerini görselleriyle yönetin."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12 };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Ara:", 16, 17));
            _txtArama = new TextBox { Location = new Point(58, 14), Width = 220, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Tür:", 292, 17));
            _cmbTurFiltre = new ComboBox { Location = new Point(332, 13), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTurFiltre.Items.AddRange(new object[] { "Tümü", "Kombi", "Klima", "Diger" });
            _cmbTurFiltre.SelectedIndex = 0;
            _cmbTurFiltre.SelectedIndexChanged += (s, e) => LoadData();
            topBar.Controls.Add(_cmbTurFiltre);

            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(486, 10);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 376, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(formCard);

            int y = 14;
            _picPreview = new PictureBox
            {
                Location = new Point(16, y),
                Size = new Size(134, 100),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Image = ImageHelper.CreatePlaceholder("Kategori", 134, 100)
            };
            formCard.Controls.Add(_picPreview);

            var btnFoto = ThemeHelper.CreateButton("Görsel Seç", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 186, 36, 8);
            btnFoto.Location = new Point(162, y + 4);
            btnFoto.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            _resimYolu = ImageHelper.SaveUploadedImage(ofd.FileName, "categories");
                            _resimSecildi = true;
                            _resimKaldirildi = false;
                            _picPreview.Image = ImageHelper.LoadImage(_resimYolu, _txtAd.Text, 134, 100);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Görsel yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };
            formCard.Controls.Add(btnFoto);

            var btnFotoKaldir = ThemeHelper.CreateButton("Görseli Kaldır", ThemeHelper.Slate, ThemeHelper.SlateDark, 186, 32, 8);
            btnFotoKaldir.Location = new Point(162, y + 48);
            btnFotoKaldir.Click += (s, e) =>
            {
                _resimYolu = null;
                _resimSecildi = false;
                _resimKaldirildi = true;
                _picPreview.Image = ImageHelper.CreatePlaceholder(string.IsNullOrWhiteSpace(_txtAd.Text) ? "Kategori" : _txtAd.Text, 134, 100);
            };
            formCard.Controls.Add(btnFotoKaldir);
            y += 114;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Seçili ID", 16, y));
            _txtId = new TextBox { Location = new Point(16, y + 19), Width = 332, ReadOnly = true, BackColor = ThemeHelper.CanvasBg, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtId); y += 50;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Kategori Adı *", 16, y));
            _txtAd = new TextBox { Location = new Point(16, y + 19), Width = 332, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtAd); y += 50;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Kategori Türü", 16, y));
            _cmbTur = new ComboBox { Location = new Point(16, y + 19), Width = 332, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTur.Items.AddRange(new object[] { "Kombi", "Klima", "Diger" });
            _cmbTur.SelectedIndex = 0;
            formCard.Controls.Add(_cmbTur); y += 50;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Genel Kategori İskontosu (%)", 16, y));
            _numIskonto = new NumericUpDown { Location = new Point(16, y + 19), Width = 332, Minimum = 0, Maximum = 100 };
            formCard.Controls.Add(_numIskonto); y += 50;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Açıklama", 16, y));
            _txtAciklama = new TextBox { Location = new Point(16, y + 19), Size = new Size(332, 62), Multiline = true, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtAciklama); y += 90;

            var btnEkle = ThemeHelper.CreateButton("Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 160, 40, 9);
            btnEkle.Location = new Point(16, y); btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 160, 40, 9);
            btnGuncelle.Location = new Point(188, y); btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            var btnSil = ThemeHelper.CreateButton("Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 160, 40, 9);
            btnSil.Location = new Point(16, y); btnSil.Click += BtnSil_Click;
            formCard.Controls.Add(btnSil);

            var btnTemizle = ThemeHelper.CreateButton("Temizle / Yeni", ThemeHelper.Slate, ThemeHelper.SlateDark, 160, 40, 9);
            btnTemizle.Location = new Point(188, y); btnTemizle.Click += (s, e) => ClearForm();
            formCard.Controls.Add(btnTemizle);

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 14, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            _dgv.SelectionChanged += Dgv_SelectionChanged;
            gridWrap.Controls.Add(_dgv);
            body.Controls.Add(gridWrap); gridWrap.BringToFront();
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelection || _dgv.CurrentRow == null) return;
            var r = _dgv.CurrentRow;
            _txtId.Text = r.Cells["Id"].Value?.ToString() ?? "";
            _txtAd.Text = r.Cells["KategoriAd"].Value?.ToString() ?? "";
            string tur = r.Cells["Tur"].Value?.ToString() ?? "Kombi";
            _cmbTur.SelectedItem = _cmbTur.Items.Contains(tur) ? tur : "Kombi";
            ThemeHelper.SetNumericSafe(_numIskonto, r.Cells["IskontoOrani"].Value);
            _txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString() ?? "";
            _resimYolu = r.Cells["ResimYolu"].Value != null && r.Cells["ResimYolu"].Value != DBNull.Value ? r.Cells["ResimYolu"].Value.ToString() : null;
            _resimSecildi = false;
            _resimKaldirildi = false;
            _picPreview.Image = ImageHelper.LoadImage(_resimYolu, _txtAd.Text, 134, 100);
        }

        private void LoadData(int? selectId = null)
        {
            try
            {
                _suppressSelection = true;
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Kategori_Listele",
                    DbHelper.Param("@Arama", _txtArama.Text.Trim()),
                    DbHelper.Param("@Tur", _cmbTurFiltre.SelectedItem?.ToString()));
                if (_dgv.Columns.Contains("ResimYolu")) _dgv.Columns["ResimYolu"].Visible = false;
                ThemeHelper.FitColumnsReadable(_dgv);

                if (_dgv.Rows.Count == 0)
                {
                    _suppressSelection = false;
                    ClearForm();
                    return;
                }

                DataGridViewRow target = _dgv.Rows[0];
                if (selectId.HasValue)
                {
                    foreach (DataGridViewRow row in _dgv.Rows)
                    {
                        if (ThemeHelper.SafeInt(row.Cells["Id"].Value) == selectId.Value)
                        {
                            target = row;
                            break;
                        }
                    }
                }

                _dgv.ClearSelection();
                target.Selected = true;
                foreach (DataGridViewCell cell in target.Cells)
                {
                    if (cell.Visible) { _dgv.CurrentCell = cell; break; }
                }
                _suppressSelection = false;
                Dgv_SelectionChanged(_dgv, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _suppressSelection = false;
                MessageBox.Show("Kategoriler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtAd.Text))
            {
                MessageBox.Show("Lütfen kategori adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtAd.Focus();
                return;
            }
            try
            {
                string imgParam = _resimSecildi ? _resimYolu : (string.IsNullOrWhiteSpace(_txtId.Text) && !_resimKaldirildi ? _resimYolu : null);
                object yeniObj = DbHelper.ExecuteStoredProcedureScalar("sp_Kategori_Ekle",
                    DbHelper.Param("@KategoriAd", _txtAd.Text.Trim()),
                    DbHelper.Param("@Tur", _cmbTur.SelectedItem?.ToString() ?? "Kombi"),
                    DbHelper.Param("@Aciklama", _txtAciklama.Text.Trim()),
                    DbHelper.Param("@ResimYolu", imgParam),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value));
                int yeniId = ThemeHelper.SafeInt(yeniObj);
                LoadData(yeniId > 0 ? (int?)yeniId : null);
                MessageBox.Show("Yeni kategori başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu isimde bir kategori zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtAd.Text))
            {
                MessageBox.Show("Kategori adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtAd.Focus();
                return;
            }
            try
            {
                object imgParam = _resimKaldirildi ? (object)"" : (_resimSecildi ? (object)_resimYolu : DBNull.Value);
                DbHelper.ExecuteStoredProcedureScalar("sp_Kategori_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@KategoriAd", _txtAd.Text.Trim()),
                    DbHelper.Param("@Tur", _cmbTur.SelectedItem?.ToString() ?? "Kombi"),
                    DbHelper.Param("@Aciklama", _txtAciklama.Text.Trim()),
                    DbHelper.Param("@ResimYolu", imgParam),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value));
                LoadData(id);
                MessageBox.Show("Kategori bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu isimde başka bir kategori zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen silmek için listeden bir kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"'{_txtAd.Text.Trim()}' kategorisini silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Kategori_Sil", DbHelper.Param("@Id", id));
                LoadData();
                MessageBox.Show("Kategori başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, null, "Bu kategoriye bağlı ürünler veya iskontolar bulunduğu için silinemez."), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            _dgv.ClearSelection();
            _suppressSelection = false;
            _txtId.Clear();
            _txtAd.Clear();
            _txtAciklama.Clear();
            _numIskonto.Value = 0;
            _resimYolu = null;
            _resimSecildi = false;
            _resimKaldirildi = false;
            _picPreview.Image = ImageHelper.CreatePlaceholder("Kategori", 134, 100);
            _txtAd.Focus();
        }
    }
}
