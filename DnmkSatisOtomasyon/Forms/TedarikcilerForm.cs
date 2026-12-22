using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class TedarikcilerForm : Form
    {
        private DataGridView _dgv;
        private TextBox _txtArama, _txtId, _txtFirma, _txtYetkili, _txtTelefon, _txtEposta, _txtSehir, _txtAdres;
        private CheckBox _chkDurum;
        private bool _suppressSelection;

        public TedarikcilerForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Tedarikçi Yönetimi", 1140, 680);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Tedarikçi Yönetimi", "Yedek parça tedarikçi firmalarını ve iletişim bilgilerini yönetin."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12 };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Ara (Firma / Şehir / Yetkili):", 16, 17));
            _txtArama = new TextBox { Location = new Point(236, 14), Width = 240, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);
            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(490, 10);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 374, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(formCard);

            int y = 14;
            _txtId = AddInput(formCard, "ID", ref y, true);
            _txtFirma = AddInput(formCard, "Firma Adı *", ref y);
            _txtYetkili = AddInput(formCard, "Yetkili Ad Soyad *", ref y);
            _txtTelefon = AddInput(formCard, "Telefon *", ref y);
            _txtEposta = AddInput(formCard, "E-Posta *", ref y);
            _txtSehir = AddInput(formCard, "Şehir *", ref y);
            _txtAdres = AddInput(formCard, "Adres", ref y);

            _chkDurum = new CheckBox { Text = "Aktif Tedarikçi", Checked = true, Location = new Point(16, y), AutoSize = true };
            formCard.Controls.Add(_chkDurum); y += 34;

            var btnEkle = ThemeHelper.CreateButton("Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 158, 40, 9);
            btnEkle.Location = new Point(16, y); btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 158, 40, 9);
            btnGuncelle.Location = new Point(184, y); btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            var btnSil = ThemeHelper.CreateButton("Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 158, 40, 9);
            btnSil.Location = new Point(16, y); btnSil.Click += BtnSil_Click;
            formCard.Controls.Add(btnSil);

            var btnTemizle = ThemeHelper.CreateButton("Temizle / Yeni", ThemeHelper.Slate, ThemeHelper.SlateDark, 158, 40, 9);
            btnTemizle.Location = new Point(184, y); btnTemizle.Click += (s, e) => ClearForm();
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
            _txtFirma.Text = r.Cells["FirmaAdi"].Value?.ToString() ?? "";
            _txtYetkili.Text = r.Cells["YetkiliAdSoyad"].Value?.ToString() ?? "";
            _txtTelefon.Text = r.Cells["Telefon"].Value?.ToString() ?? "";
            _txtEposta.Text = r.Cells["Eposta"].Value?.ToString() ?? "";
            _txtSehir.Text = r.Cells["Sehir"].Value?.ToString() ?? "";
            _txtAdres.Text = r.Cells["Adres"].Value?.ToString() ?? "";
            _chkDurum.Checked = ThemeHelper.SafeBool(r.Cells["Durum"].Value, true);
        }

        private TextBox AddInput(Panel parent, string label, ref int y, bool ro = false)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, 16, y));
            var tb = new TextBox { Location = new Point(16, y + 18), Width = 326, ReadOnly = ro, BorderStyle = BorderStyle.FixedSingle };
            if (ro) tb.BackColor = ThemeHelper.CanvasBg;
            parent.Controls.Add(tb); y += 48;
            return tb;
        }

        private void LoadData(int? selectId = null)
        {
            try
            {
                _suppressSelection = true;
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Tedarikci_Listele", DbHelper.Param("@Arama", _txtArama.Text.Trim()));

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
                MessageBox.Show("Tedarikçiler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateRequired()
        {
            if (string.IsNullOrWhiteSpace(_txtFirma.Text) || string.IsNullOrWhiteSpace(_txtYetkili.Text) ||
                string.IsNullOrWhiteSpace(_txtTelefon.Text) || string.IsNullOrWhiteSpace(_txtEposta.Text) ||
                string.IsNullOrWhiteSpace(_txtSehir.Text))
            {
                MessageBox.Show("Lütfen yıldızlı (*) zorunlu alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!ValidateRequired()) return;
            try
            {
                object yeniObj = DbHelper.ExecuteStoredProcedureScalar("sp_Tedarikci_Ekle",
                    DbHelper.Param("@FirmaAdi", _txtFirma.Text.Trim()),
                    DbHelper.Param("@YetkiliAdSoyad", _txtYetkili.Text.Trim()),
                    DbHelper.Param("@Telefon", _txtTelefon.Text.Trim()),
                    DbHelper.Param("@Eposta", _txtEposta.Text.Trim()),
                    DbHelper.Param("@Sehir", _txtSehir.Text.Trim()),
                    DbHelper.Param("@Adres", _txtAdres.Text.Trim()));
                int yeniId = ThemeHelper.SafeInt(yeniObj);
                LoadData(yeniId > 0 ? (int?)yeniId : null);
                MessageBox.Show("Yeni tedarikçi başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu tedarikçi kaydı zaten mevcut."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir tedarikçi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateRequired()) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Tedarikci_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@FirmaAdi", _txtFirma.Text.Trim()),
                    DbHelper.Param("@YetkiliAdSoyad", _txtYetkili.Text.Trim()),
                    DbHelper.Param("@Telefon", _txtTelefon.Text.Trim()),
                    DbHelper.Param("@Eposta", _txtEposta.Text.Trim()),
                    DbHelper.Param("@Sehir", _txtSehir.Text.Trim()),
                    DbHelper.Param("@Adres", _txtAdres.Text.Trim()),
                    DbHelper.Param("@Durum", _chkDurum.Checked));
                LoadData(id);
                MessageBox.Show("Tedarikçi bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen silmek için listeden bir tedarikçi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Tedarikçiyi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Tedarikci_Sil", DbHelper.Param("@Id", id));
                LoadData();
                MessageBox.Show("Tedarikçi başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, null, "Bu tedarikçiye bağlı ürünler bulunduğu için silinemez."), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            _dgv.ClearSelection();
            _suppressSelection = false;
            _txtId.Clear(); _txtFirma.Clear(); _txtYetkili.Clear(); _txtTelefon.Clear(); _txtEposta.Clear(); _txtSehir.Clear(); _txtAdres.Clear(); _chkDurum.Checked = true;
            _txtFirma.Focus();
        }
    }
}
