using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class MarkalarForm : Form
    {
        private DataGridView _dgv;
        private PictureBox _picLogo;
        private TextBox _txtArama, _txtId, _txtMarkaAdi;
        private NumericUpDown _numSira;
        private string _logoYolu;
        private bool _logoSecildi;
        private bool _logoKaldirildi;
        private bool _suppressSelection;

        public MarkalarForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Marka Yönetimi", 1080, 660);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Marka Yönetimi", "Kombi ve klima markalarını logoları ve sıralama numaralarıyla yönetin."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12 };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Marka Ara:", 16, 17));
            _txtArama = new TextBox { Location = new Point(108, 14), Width = 240, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);
            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(362, 10);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 374, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(formCard);

            int y = 16;
            _picLogo = new PictureBox
            {
                Location = new Point(16, y),
                Size = new Size(136, 94),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Image = ImageHelper.CreatePlaceholder("Marka Logosu", 136, 94)
            };
            formCard.Controls.Add(_picLogo);

            var btnLogo = ThemeHelper.CreateButton("Logo Seç", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 182, 36, 8);
            btnLogo.Location = new Point(164, y + 2);
            btnLogo.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            _logoYolu = ImageHelper.SaveUploadedImage(ofd.FileName, "brands");
                            _logoSecildi = true;
                            _logoKaldirildi = false;
                            _picLogo.Image = ImageHelper.LoadImage(_logoYolu, _txtMarkaAdi.Text, 136, 94);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Logo yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };
            formCard.Controls.Add(btnLogo);

            var btnLogoKaldir = ThemeHelper.CreateButton("Logoyu Kaldır", ThemeHelper.Slate, ThemeHelper.SlateDark, 182, 32, 8);
            btnLogoKaldir.Location = new Point(164, y + 46);
            btnLogoKaldir.Click += (s, e) =>
            {
                _logoYolu = null;
                _logoSecildi = false;
                _logoKaldirildi = true;
                _picLogo.Image = ImageHelper.CreatePlaceholder(string.IsNullOrWhiteSpace(_txtMarkaAdi.Text) ? "Marka Logosu" : _txtMarkaAdi.Text, 136, 94);
            };
            formCard.Controls.Add(btnLogoKaldir);
            y += 108;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Seçili ID", 16, y));
            _txtId = new TextBox { Location = new Point(16, y + 19), Width = 330, ReadOnly = true, BackColor = ThemeHelper.CanvasBg, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtId); y += 52;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Marka Adı *", 16, y));
            _txtMarkaAdi = new TextBox { Location = new Point(16, y + 19), Width = 330, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(_txtMarkaAdi); y += 52;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Sıra No", 16, y));
            _numSira = new NumericUpDown { Location = new Point(16, y + 19), Width = 330, Minimum = 0, Maximum = 9999 };
            formCard.Controls.Add(_numSira); y += 62;

            var btnEkle = ThemeHelper.CreateButton("Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 160, 40, 9);
            btnEkle.Location = new Point(16, y); btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 160, 40, 9);
            btnGuncelle.Location = new Point(186, y); btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            var btnSil = ThemeHelper.CreateButton("Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 160, 40, 9);
            btnSil.Location = new Point(16, y); btnSil.Click += BtnSil_Click;
            formCard.Controls.Add(btnSil);

            var btnTemizle = ThemeHelper.CreateButton("Temizle / Yeni", ThemeHelper.Slate, ThemeHelper.SlateDark, 160, 40, 9);
            btnTemizle.Location = new Point(186, y); btnTemizle.Click += (s, e) => ClearForm();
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
            _txtMarkaAdi.Text = r.Cells["MarkaAdi"].Value?.ToString() ?? "";
            ThemeHelper.SetNumericSafe(_numSira, r.Cells["Sira"].Value);
            _logoYolu = r.Cells["LogoResim"].Value != null && r.Cells["LogoResim"].Value != DBNull.Value ? r.Cells["LogoResim"].Value.ToString() : null;
            _logoSecildi = false;
            _logoKaldirildi = false;
            _picLogo.Image = ImageHelper.LoadImage(_logoYolu, _txtMarkaAdi.Text, 136, 94);
        }

        private void LoadData(int? selectId = null)
        {
            try
            {
                _suppressSelection = true;
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Marka_Listele", DbHelper.Param("@Arama", _txtArama.Text.Trim()));
                if (_dgv.Columns.Contains("LogoResim")) _dgv.Columns["LogoResim"].Visible = false;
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
                if (target.Cells.Count > 0)
                {
                    foreach (DataGridViewCell cell in target.Cells)
                    {
                        if (cell.Visible) { _dgv.CurrentCell = cell; break; }
                    }
                }
                _suppressSelection = false;
                Dgv_SelectionChanged(_dgv, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _suppressSelection = false;
                MessageBox.Show("Markalar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtMarkaAdi.Text))
            {
                MessageBox.Show("Lütfen marka adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtMarkaAdi.Focus();
                return;
            }
            try
            {
                string logoParam = _logoSecildi ? _logoYolu : (string.IsNullOrWhiteSpace(_txtId.Text) && !_logoKaldirildi ? _logoYolu : null);
                object yeniObj = DbHelper.ExecuteStoredProcedureScalar("sp_Marka_Ekle",
                    DbHelper.Param("@MarkaAdi", _txtMarkaAdi.Text.Trim()),
                    DbHelper.Param("@LogoResim", logoParam),
                    DbHelper.Param("@Sira", (int)_numSira.Value));
                int yeniId = ThemeHelper.SafeInt(yeniObj);
                LoadData(yeniId > 0 ? (int?)yeniId : null);
                MessageBox.Show("Yeni marka başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu isimde bir marka zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir marka seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtMarkaAdi.Text))
            {
                MessageBox.Show("Marka adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtMarkaAdi.Focus();
                return;
            }
            try
            {
                object logoParam = _logoKaldirildi ? (object)"" : (_logoSecildi ? (object)_logoYolu : DBNull.Value);
                DbHelper.ExecuteStoredProcedureScalar("sp_Marka_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@MarkaAdi", _txtMarkaAdi.Text.Trim()),
                    DbHelper.Param("@LogoResim", logoParam),
                    DbHelper.Param("@Sira", (int)_numSira.Value));
                LoadData(id);
                MessageBox.Show("Marka bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu isimde başka bir marka zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen silmek için listeden bir marka seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"'{_txtMarkaAdi.Text.Trim()}' markasını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Marka_Sil", DbHelper.Param("@Id", id));
                LoadData();
                MessageBox.Show("Marka başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ThemeHelper.FormatDbError(ex, null, "Bu markaya bağlı aktif veya arşivlenmiş ürünler bulunduğu için silinemez."), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            _dgv.ClearSelection();
            _suppressSelection = false;
            _txtId.Clear();
            _txtMarkaAdi.Clear();
            _numSira.Value = 0;
            _logoYolu = null;
            _logoSecildi = false;
            _logoKaldirildi = false;
            _picLogo.Image = ImageHelper.CreatePlaceholder("Marka Logosu", 136, 94);
            _txtMarkaAdi.Focus();
        }
    }
}
