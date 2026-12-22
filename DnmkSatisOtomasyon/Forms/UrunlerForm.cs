using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class UrunlerForm : Form
    {
        private DataGridView _dgv;
        private PictureBox _picPreview;
        private TextBox _txtArama, _txtId, _txtUrunAdi, _txtParcaKodu, _txtModel, _txtAciklama;
        private ComboBox _cmbKategori, _cmbMarka, _cmbTedarikci, _cmbTur, _cmbParaBirimi;
        private NumericUpDown _numFiyat, _numStok, _numKdv, _numIskonto;
        private CheckBox _chkSadeceAktif;
        private string _selectedFotoYolu;
        private bool _fotoSecildi;
        private bool _seciliDurum = true;
        private bool _suppressSelection;

        public UrunlerForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Ürün Yönetimi", 1300, 780);
            InitializeUi();
            LoadLookups();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Ürün Yönetimi", "Yedek parça ekleme, güncelleme, görsel yükleme, fiyat ve stok kontrolü."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body);
            body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 56, FillColor = Color.White, CornerRadius = 12 };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Ara (Ürün / OEM / Marka):", 16, 18));
            _txtArama = new TextBox { Location = new Point(224, 15), Width = 244, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);

            _chkSadeceAktif = new CheckBox { Text = "Sadece Aktif Ürünler", Location = new Point(484, 17), AutoSize = true };
            _chkSadeceAktif.CheckedChanged += (s, e) => LoadData();
            topBar.Controls.Add(_chkSadeceAktif);

            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(662, 11);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 400, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(formCard);

            int y = 14;
            _picPreview = new PictureBox
            {
                Location = new Point(16, y),
                Size = new Size(140, 108),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Image = ImageHelper.CreatePlaceholder("Ürün Görseli", 140, 108)
            };
            formCard.Controls.Add(_picPreview);

            var btnFoto = ThemeHelper.CreateButton("Görsel Seç / Yükle", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 194, 38, 8);
            btnFoto.Location = new Point(168, y + 14);
            btnFoto.Click += BtnFoto_Click;
            formCard.Controls.Add(btnFoto);

            formCard.Controls.Add(ThemeHelper.CreateLabel("Seçili ID:", 168, y + 68));
            _txtId = new TextBox { Location = new Point(246, y + 66), Width = 116, ReadOnly = true, BackColor = ThemeHelper.CanvasBg, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtId);
            y += 122;

            _txtUrunAdi = AddText(formCard, "Ürün Adı *", ref y);
            _txtParcaKodu = AddText(formCard, "Parça Kodu (OEM) *", ref y);

            formCard.Controls.Add(ThemeHelper.CreateLabel("Kategori *", 16, y));
            _cmbKategori = new ComboBox { Location = new Point(16, y + 18), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            formCard.Controls.Add(_cmbKategori); y += 46;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Marka *", 16, y));
            _cmbMarka = new ComboBox { Location = new Point(16, y + 18), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            formCard.Controls.Add(_cmbMarka); y += 46;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Tedarikçi *", 16, y));
            _cmbTedarikci = new ComboBox { Location = new Point(16, y + 18), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            formCard.Controls.Add(_cmbTedarikci); y += 46;

            _txtModel = AddText(formCard, "Model Uyumluluk", ref y);

            formCard.Controls.Add(ThemeHelper.CreateLabel("Fiyat / Para Birimi / KDV (%)", 16, y));
            _numFiyat = new NumericUpDown { Location = new Point(16, y + 18), Width = 136, Maximum = 1000000, DecimalPlaces = 2 };
            _cmbParaBirimi = new ComboBox { Location = new Point(160, y + 18), Width = 88, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbParaBirimi.Items.AddRange(new object[] { "TRY", "USD", "EUR" });
            _cmbParaBirimi.SelectedIndex = 0;
            _numKdv = new NumericUpDown { Location = new Point(256, y + 18), Width = 100, Maximum = 100, Value = 20 };
            formCard.Controls.AddRange(new Control[] { _numFiyat, _cmbParaBirimi, _numKdv }); y += 48;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Stok / İskonto (%) / Tür", 16, y));
            _numStok = new NumericUpDown { Location = new Point(16, y + 18), Width = 105, Maximum = 100000 };
            _numIskonto = new NumericUpDown { Location = new Point(129, y + 18), Width = 96, Maximum = 100 };
            _cmbTur = new ComboBox { Location = new Point(233, y + 18), Width = 123, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTur.Items.AddRange(new object[] { "Kombi", "Klima", "Diger" });
            _cmbTur.SelectedIndex = 0;
            formCard.Controls.AddRange(new Control[] { _numStok, _numIskonto, _cmbTur }); y += 48;

            _txtAciklama = AddText(formCard, "Ürün Açıklaması", ref y);

            var btnEkle = ThemeHelper.CreateButton("Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 166, 40, 9);
            btnEkle.Location = new Point(16, y);
            btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 166, 40, 9);
            btnGuncelle.Location = new Point(190, y);
            btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            var btnPasif = ThemeHelper.CreateButton("Pasife Al / Arşivle", ThemeHelper.Danger, ThemeHelper.DangerDark, 166, 40, 9);
            btnPasif.Location = new Point(16, y);
            btnPasif.Click += BtnSil_Click;
            formCard.Controls.Add(btnPasif);

            var btnAktif = ThemeHelper.CreateButton("Tekrar Aktif Et", ThemeHelper.Purple, ThemeHelper.PurpleDark, 166, 40, 9);
            btnAktif.Location = new Point(190, y);
            btnAktif.Click += BtnAktifEt_Click;
            formCard.Controls.Add(btnAktif); y += 48;

            var btnTemizle = ThemeHelper.CreateButton("Formu Temizle", ThemeHelper.Slate, ThemeHelper.SlateDark, 340, 36, 8);
            btnTemizle.Location = new Point(16, y);
            btnTemizle.Click += (s, e) => ClearForm();
            formCard.Controls.Add(btnTemizle);

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 14, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            _dgv.SelectionChanged += Dgv_SelectionChanged;
            gridWrap.Controls.Add(_dgv);
            body.Controls.Add(gridWrap);
            gridWrap.BringToFront();
        }

        private TextBox AddText(Panel parent, string label, ref int y)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, 16, y));
            var tb = new TextBox { Location = new Point(16, y + 18), Width = 340, BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(tb);
            y += 45;
            return tb;
        }

        private void BtnFoto_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _selectedFotoYolu = ImageHelper.SaveUploadedImage(ofd.FileName, "products");
                        _fotoSecildi = true;
                        _picPreview.Image = ImageHelper.LoadImage(_selectedFotoYolu, _txtUrunAdi.Text, 140, 108);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Görsel yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadLookups()
        {
            try
            {
                _cmbKategori.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Kategori_Listele");
                _cmbKategori.DisplayMember = "KategoriAd"; _cmbKategori.ValueMember = "Id";

                _cmbMarka.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Marka_Listele");
                _cmbMarka.DisplayMember = "MarkaAdi"; _cmbMarka.ValueMember = "Id";

                _cmbTedarikci.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Tedarikci_Listele");
                _cmbTedarikci.DisplayMember = "FirmaAdi"; _cmbTedarikci.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim listeleri yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData(int? selectId = null)
        {
            try
            {
                _suppressSelection = true;
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Urun_Listele",
                    DbHelper.Param("@Arama", _txtArama.Text.Trim()),
                    DbHelper.Param("@KategoriId", DBNull.Value),
                    DbHelper.Param("@MarkaId", DBNull.Value),
                    DbHelper.Param("@UrunTuru", DBNull.Value),
                    DbHelper.Param("@SadeceAktifler", _chkSadeceAktif.Checked),
                    DbHelper.Param("@SadeceStokta", false));

                foreach (string col in new[] { "KategoriId", "MarkaId", "TedarikciId", "FotografYolu", "KategoriIskonto", "AnaSayfadaGoster", "CokGiden", "Aciklama" })
                    if (_dgv.Columns.Contains(col)) _dgv.Columns[col].Visible = false;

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
                MessageBox.Show("Ürünler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelection || _dgv.CurrentRow == null) return;
            var r = _dgv.CurrentRow;
            _txtId.Text = r.Cells["Id"].Value?.ToString() ?? "";
            _txtUrunAdi.Text = r.Cells["UrunAdi"].Value?.ToString() ?? "";
            _txtParcaKodu.Text = r.Cells["ParcaKodu"].Value?.ToString() ?? "";
            if (r.Cells["KategoriId"].Value != null && r.Cells["KategoriId"].Value != DBNull.Value) _cmbKategori.SelectedValue = ThemeHelper.SafeInt(r.Cells["KategoriId"].Value);
            if (r.Cells["MarkaId"].Value != null && r.Cells["MarkaId"].Value != DBNull.Value) _cmbMarka.SelectedValue = ThemeHelper.SafeInt(r.Cells["MarkaId"].Value);
            if (r.Cells["TedarikciId"].Value != null && r.Cells["TedarikciId"].Value != DBNull.Value) _cmbTedarikci.SelectedValue = ThemeHelper.SafeInt(r.Cells["TedarikciId"].Value);
            _txtModel.Text = r.Cells["ModelUyumluluk"].Value?.ToString() ?? "";
            ThemeHelper.SetNumericSafe(_numFiyat, r.Cells["Fiyat"].Value);
            string pb = r.Cells["ParaBirimi"].Value?.ToString() ?? "TRY";
            _cmbParaBirimi.SelectedItem = _cmbParaBirimi.Items.Contains(pb) ? pb : "TRY";
            ThemeHelper.SetNumericSafe(_numKdv, r.Cells["KdvOrani"].Value, 20);
            ThemeHelper.SetNumericSafe(_numStok, r.Cells["StokMiktari"].Value);
            ThemeHelper.SetNumericSafe(_numIskonto, r.Cells["IskontoOrani"].Value);
            string tur = r.Cells["UrunTuru"].Value?.ToString() ?? "Kombi";
            _cmbTur.SelectedItem = _cmbTur.Items.Contains(tur) ? tur : "Kombi";
            _txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString() ?? "";
            _seciliDurum = ThemeHelper.SafeBool(r.Cells["Durum"].Value, true);
            _selectedFotoYolu = r.Cells["FotografYolu"].Value != null && r.Cells["FotografYolu"].Value != DBNull.Value ? r.Cells["FotografYolu"].Value.ToString() : null;
            _fotoSecildi = false;
            _picPreview.Image = ImageHelper.LoadImage(_selectedFotoYolu, _txtUrunAdi.Text, 140, 108);
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtUrunAdi.Text) || string.IsNullOrWhiteSpace(_txtParcaKodu.Text))
            {
                MessageBox.Show("Ürün adı ve parça kodu zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cmbKategori.SelectedValue == null || _cmbMarka.SelectedValue == null || _cmbTedarikci.SelectedValue == null)
            {
                MessageBox.Show("Kategori, marka ve tedarikçi seçilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string fotoParam = _fotoSecildi ? _selectedFotoYolu : (string.IsNullOrWhiteSpace(_txtId.Text) ? _selectedFotoYolu : null);
                object yeniObj = DbHelper.ExecuteStoredProcedureScalar("sp_Urun_Ekle",
                    DbHelper.Param("@KategoriId", _cmbKategori.SelectedValue),
                    DbHelper.Param("@MarkaId", _cmbMarka.SelectedValue),
                    DbHelper.Param("@TedarikciId", _cmbTedarikci.SelectedValue),
                    DbHelper.Param("@UrunAdi", _txtUrunAdi.Text.Trim()),
                    DbHelper.Param("@ParcaKodu", _txtParcaKodu.Text.Trim()),
                    DbHelper.Param("@ModelUyumluluk", _txtModel.Text.Trim()),
                    DbHelper.Param("@Fiyat", _numFiyat.Value),
                    DbHelper.Param("@ParaBirimi", _cmbParaBirimi.SelectedItem?.ToString() ?? "TRY"),
                    DbHelper.Param("@KdvOrani", (int)_numKdv.Value),
                    DbHelper.Param("@StokMiktari", (int)_numStok.Value),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value),
                    DbHelper.Param("@UrunTuru", _cmbTur.SelectedItem?.ToString() ?? "Kombi"),
                    DbHelper.Param("@FotografYolu", fotoParam),
                    DbHelper.Param("@Aciklama", _txtAciklama.Text.Trim()));
                int yeniId = ThemeHelper.SafeInt(yeniObj);
                LoadData(yeniId > 0 ? (int?)yeniId : null);
                MessageBox.Show("Yeni ürün başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu parça koduna (OEM) sahip bir ürün zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtUrunAdi.Text) || string.IsNullOrWhiteSpace(_txtParcaKodu.Text))
            {
                MessageBox.Show("Ürün adı ve parça kodu boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Urun_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@KategoriId", _cmbKategori.SelectedValue),
                    DbHelper.Param("@MarkaId", _cmbMarka.SelectedValue),
                    DbHelper.Param("@TedarikciId", _cmbTedarikci.SelectedValue),
                    DbHelper.Param("@UrunAdi", _txtUrunAdi.Text.Trim()),
                    DbHelper.Param("@ParcaKodu", _txtParcaKodu.Text.Trim()),
                    DbHelper.Param("@ModelUyumluluk", _txtModel.Text.Trim()),
                    DbHelper.Param("@Fiyat", _numFiyat.Value),
                    DbHelper.Param("@ParaBirimi", _cmbParaBirimi.SelectedItem?.ToString() ?? "TRY"),
                    DbHelper.Param("@KdvOrani", (int)_numKdv.Value),
                    DbHelper.Param("@StokMiktari", (int)_numStok.Value),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value),
                    DbHelper.Param("@UrunTuru", _cmbTur.SelectedItem?.ToString() ?? "Kombi"),
                    DbHelper.Param("@FotografYolu", _fotoSecildi ? (object)_selectedFotoYolu : DBNull.Value),
                    DbHelper.Param("@Aciklama", _txtAciklama.Text.Trim()),
                    DbHelper.Param("@Durum", _seciliDurum));
                LoadData(id);
                MessageBox.Show("Ürün bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu parça kodu başka bir üründe kullanılıyor."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen arşivlemek için listeden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Seçili ürünü arşivleyip satıştan kaldırmak istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Urun_Sil", DbHelper.Param("@Id", id));
                LoadData(id);
                MessageBox.Show("Ürün arşivlenerek pasif duruma alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAktifEt_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen aktif etmek için listeden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Urun_AktifEt", DbHelper.Param("@Id", id));
                LoadData(id);
                MessageBox.Show("Ürün tekrar satışa açıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            _dgv.ClearSelection();
            _suppressSelection = false;
            _txtId.Clear(); _txtUrunAdi.Clear(); _txtParcaKodu.Clear(); _txtModel.Clear();
            _txtAciklama.Clear(); _numFiyat.Value = 0; _numStok.Value = 0; _numIskonto.Value = 0; _numKdv.Value = 20;
            _selectedFotoYolu = null;
            _fotoSecildi = false;
            _seciliDurum = true;
            _picPreview.Image = ImageHelper.CreatePlaceholder("Ürün Görseli", 140, 108);
            _txtUrunAdi.Focus();
        }
    }
}
