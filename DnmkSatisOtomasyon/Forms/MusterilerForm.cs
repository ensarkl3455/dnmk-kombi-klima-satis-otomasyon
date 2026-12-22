using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class MusterilerForm : Form
    {
        private DataGridView _dgv;
        private DataGridView _dgvLogs;
        private TextBox _txtArama, _txtId, _txtAdSoyad, _txtEposta, _txtTelefon, _txtFirma, _txtVergiD, _txtVergiNo, _txtFirmaTuru, _txtAdres;
        private ComboBox _cmbRol;
        private NumericUpDown _numIskonto;
        private CheckBox _chkOnayli, _chkDurum;
        private ModernButton _btnOnay, _btnSil;
        private Label _lblAnaAdminKoruma;
        private bool _suppressSelection;

        public MusterilerForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Müşteri & Bayi Yönetimi", 1320, 780);
            InitializeUi();
            LoadData();
        }

        private bool IsSelectedAnaAdmin()
        {
            if (int.TryParse(_txtId.Text, out int id) && id == 1) return true;
            return _txtEposta.Text.Trim().Equals("dinamikteknik919@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyAnaAdminGuard()
        {
            bool anaAdmin = IsSelectedAnaAdmin();
            _lblAnaAdminKoruma.Visible = anaAdmin;
            _cmbRol.Enabled = !anaAdmin;
            _chkOnayli.Enabled = !anaAdmin;
            _chkDurum.Enabled = !anaAdmin;
            _btnOnay.Enabled = !anaAdmin;
            _btnSil.Enabled = !anaAdmin;
            if (anaAdmin)
            {
                _cmbRol.SelectedItem = "Admin";
                _chkOnayli.Checked = true;
                _chkDurum.Checked = true;
            }
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Müşteri & Kurumsal Bayi Yönetimi", "Bayi onayları, firma cari iskontoları, yetki ayarları ve giriş kayıtları."));

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            Controls.Add(tabs); tabs.BringToFront();

            var tabUsers = new TabPage("Müşteriler & Bayiler") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            var tabLogs = new TabPage("Giriş Kayıtları") { BackColor = ThemeHelper.CanvasBg, Padding = new Padding(14) };
            tabs.TabPages.Add(tabUsers);
            tabs.TabPages.Add(tabLogs);

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12 };
            tabUsers.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Ara (Ad / Firma / E-Posta):", 16, 17));
            _txtArama = new TextBox { Location = new Point(214, 14), Width = 250, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            topBar.Controls.Add(_txtArama);
            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 126, 34, 8);
            btnAra.Location = new Point(478, 10);
            btnAra.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnAra);

            var formCard = new ModernPanel { Dock = DockStyle.Right, Width = 396, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            tabUsers.Controls.Add(formCard);

            int y = 14;
            _lblAnaAdminKoruma = new Label
            {
                Text = "Ana Yönetici Hesabı — Onay, Yetki ve Silme Korumalı",
                UseMnemonic = false,
                BackColor = Color.FromArgb(224, 242, 254),
                ForeColor = ThemeHelper.PrimaryDark,
                Font = new Font("Segoe UI Semibold", 8.5F),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(16, y),
                Size = new Size(346, 28),
                Visible = false
            };
            formCard.Controls.Add(_lblAnaAdminKoruma);
            y += 34;

            _txtId = AddInput(formCard, "ID", ref y, true);
            _txtAdSoyad = AddInput(formCard, "Ad Soyad *", ref y);
            _txtEposta = AddInput(formCard, "E-Posta *", ref y);
            _txtFirma = AddInput(formCard, "Firma Unvanı", ref y);
            _txtTelefon = AddInput(formCard, "Telefon", ref y);
            _txtFirmaTuru = AddInput(formCard, "Faaliyet Türü", ref y);
            _txtVergiD = AddInput(formCard, "Vergi Dairesi", ref y);
            _txtVergiNo = AddInput(formCard, "Vergi No", ref y);
            _txtAdres = AddInput(formCard, "Adres", ref y);

            formCard.Controls.Add(ThemeHelper.CreateLabel("Hesap Rolü", 16, y));
            formCard.Controls.Add(ThemeHelper.CreateLabel("Genel İskonto (%)", 194, y));
            _cmbRol = new ComboBox { Location = new Point(16, y + 20), Width = 166, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbRol.Items.AddRange(new object[] { "Musteri", "Admin" });
            _cmbRol.SelectedIndex = 0;
            _numIskonto = new NumericUpDown { Location = new Point(194, y + 20), Width = 168, Minimum = 0, Maximum = 100 };
            formCard.Controls.AddRange(new Control[] { _cmbRol, _numIskonto }); y += 54;

            _chkOnayli = new CheckBox { Text = "Bayilik Onaylı", Checked = true, Location = new Point(16, y), AutoSize = true };
            _chkDurum = new CheckBox { Text = "Aktif Hesap", Checked = true, Location = new Point(194, y), AutoSize = true };
            formCard.Controls.AddRange(new Control[] { _chkOnayli, _chkDurum }); y += 34;

            var btnEkle = ThemeHelper.CreateButton("Kaydet", ThemeHelper.Success, ThemeHelper.SuccessDark, 168, 40, 9);
            btnEkle.Location = new Point(16, y); btnEkle.Click += BtnEkle_Click;
            formCard.Controls.Add(btnEkle);

            var btnGuncelle = ThemeHelper.CreateButton("Güncelle", ThemeHelper.Warning, ThemeHelper.WarningDark, 168, 40, 9);
            btnGuncelle.Location = new Point(194, y); btnGuncelle.Click += BtnGuncelle_Click;
            formCard.Controls.Add(btnGuncelle); y += 48;

            _btnOnay = ThemeHelper.CreateButton("Onayı Değiştir", ThemeHelper.Purple, ThemeHelper.PurpleDark, 168, 40, 9);
            _btnOnay.Location = new Point(16, y); _btnOnay.Click += BtnOnay_Click;
            formCard.Controls.Add(_btnOnay);

            _btnSil = ThemeHelper.CreateButton("Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 168, 40, 9);
            _btnSil.Location = new Point(194, y); _btnSil.Click += BtnSil_Click;
            formCard.Controls.Add(_btnSil); y += 48;

            var btnTemizle = ThemeHelper.CreateButton("Formu Temizle / Yeni Kayıt", ThemeHelper.Slate, ThemeHelper.SlateDark, 346, 36, 8);
            btnTemizle.Location = new Point(16, y); btnTemizle.Click += (s, e) => ClearForm();
            formCard.Controls.Add(btnTemizle); y += 50;

            formCard.Controls.Add(new Panel { Location = new Point(16, y), Size = new Size(10, 14) });

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 14, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            _dgv.SelectionChanged += Dgv_SelectionChanged;
            gridWrap.Controls.Add(_dgv);
            tabUsers.Controls.Add(gridWrap); gridWrap.BringToFront();

            _dgvLogs = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvLogs);
            tabLogs.Controls.Add(_dgvLogs);
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelection || _dgv.CurrentRow == null) return;
            var r = _dgv.CurrentRow;
            _txtId.Text = r.Cells["Id"].Value?.ToString() ?? "";
            _txtAdSoyad.Text = r.Cells["AdSoyad"].Value?.ToString() ?? "";
            _txtEposta.Text = r.Cells["Eposta"].Value?.ToString() ?? "";
            _txtFirma.Text = r.Cells["FirmaAdi"].Value?.ToString() ?? "";
            _txtTelefon.Text = r.Cells["Telefon"].Value?.ToString() ?? "";
            _txtFirmaTuru.Text = r.Cells["FirmaTuru"].Value?.ToString() ?? "";
            _txtVergiD.Text = r.Cells["VergiDairesi"].Value?.ToString() ?? "";
            _txtVergiNo.Text = r.Cells["VergiNo"].Value?.ToString() ?? "";
            _txtAdres.Text = r.Cells["Adres"].Value?.ToString() ?? "";
            string rol = r.Cells["Rol"].Value?.ToString() ?? "Musteri";
            _cmbRol.SelectedItem = _cmbRol.Items.Contains(rol) ? rol : "Musteri";
            ThemeHelper.SetNumericSafe(_numIskonto, r.Cells["IskontoOrani"].Value);
            _chkOnayli.Checked = ThemeHelper.SafeBool(r.Cells["Onaylandi"].Value, true);
            _chkDurum.Checked = ThemeHelper.SafeBool(r.Cells["Durum"].Value, true);
            ApplyAnaAdminGuard();
        }

        private TextBox AddInput(Panel parent, string label, ref int y, bool ro = false)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, 16, y));
            var tb = new TextBox { Location = new Point(16, y + 19), Width = 346, ReadOnly = ro, BorderStyle = BorderStyle.FixedSingle };
            if (ro) tb.BackColor = ThemeHelper.CanvasBg;
            parent.Controls.Add(tb); y += 48;
            return tb;
        }

        private void LoadData(int? selectId = null)
        {
            try
            {
                _suppressSelection = true;
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Musteri_Listele", DbHelper.Param("@Arama", _txtArama.Text.Trim()));
                _dgvLogs.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_GirisLog_Listele", DbHelper.Param("@Top", 150));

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
                MessageBox.Show("Müşteri kayıtları yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            _dgv.ClearSelection();
            _suppressSelection = false;
            _txtId.Clear(); _txtAdSoyad.Clear(); _txtEposta.Clear(); _txtFirma.Clear();
            _txtTelefon.Clear(); _txtFirmaTuru.Clear(); _txtVergiD.Clear(); _txtVergiNo.Clear(); _txtAdres.Clear();
            _cmbRol.SelectedIndex = 0;
            _numIskonto.Value = 0;
            _chkOnayli.Checked = true;
            _chkDurum.Checked = true;
            ApplyAnaAdminGuard();
            _txtAdSoyad.Focus();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtAdSoyad.Text) || string.IsNullOrWhiteSpace(_txtEposta.Text))
            {
                MessageBox.Show("Ad Soyad ve E-Posta alanları zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                object yeniObj = DbHelper.ExecuteStoredProcedureScalar("sp_Musteri_Ekle",
                    DbHelper.Param("@AdSoyad", _txtAdSoyad.Text.Trim()),
                    DbHelper.Param("@Eposta", _txtEposta.Text.Trim()),
                    DbHelper.Param("@Sifre", PasswordHasher.HashPassword("Musteri123!")),
                    DbHelper.Param("@Rol", _cmbRol.SelectedItem?.ToString() ?? "Musteri"),
                    DbHelper.Param("@Telefon", _txtTelefon.Text.Trim()),
                    DbHelper.Param("@Adres", _txtAdres.Text.Trim()),
                    DbHelper.Param("@FirmaAdi", _txtFirma.Text.Trim()),
                    DbHelper.Param("@VergiDairesi", _txtVergiD.Text.Trim()),
                    DbHelper.Param("@VergiNo", _txtVergiNo.Text.Trim()),
                    DbHelper.Param("@FirmaTuru", _txtFirmaTuru.Text.Trim()),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value),
                    DbHelper.Param("@Onaylandi", _chkOnayli.Checked));
                int yeniId = ThemeHelper.SafeInt(yeniObj);
                LoadData(yeniId > 0 ? (int?)yeniId : null);
                MessageBox.Show("Yeni hesap oluşturuldu (Varsayılan şifre: Musteri123!).", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu e-posta adresi zaten kayıtlı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtAdSoyad.Text) || string.IsNullOrWhiteSpace(_txtEposta.Text))
            {
                MessageBox.Show("Ad Soyad ve E-Posta alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsSelectedAnaAdmin() && (!_chkOnayli.Checked || !_chkDurum.Checked || (_cmbRol.SelectedItem?.ToString() ?? "") != "Admin"))
            {
                MessageBox.Show("Ana yönetici hesabının onayı, aktifliği veya yönetici yetkisi kaldırılamaz!", "Koruma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ApplyAnaAdminGuard();
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Musteri_Guncelle",
                    DbHelper.Param("@Id", id),
                    DbHelper.Param("@AdSoyad", _txtAdSoyad.Text.Trim()),
                    DbHelper.Param("@Eposta", _txtEposta.Text.Trim()),
                    DbHelper.Param("@Rol", _cmbRol.SelectedItem?.ToString() ?? "Musteri"),
                    DbHelper.Param("@Telefon", _txtTelefon.Text.Trim()),
                    DbHelper.Param("@Adres", _txtAdres.Text.Trim()),
                    DbHelper.Param("@FirmaAdi", _txtFirma.Text.Trim()),
                    DbHelper.Param("@VergiDairesi", _txtVergiD.Text.Trim()),
                    DbHelper.Param("@VergiNo", _txtVergiNo.Text.Trim()),
                    DbHelper.Param("@FirmaTuru", _txtFirmaTuru.Text.Trim()),
                    DbHelper.Param("@IskontoOrani", (int)_numIskonto.Value),
                    DbHelper.Param("@Onaylandi", _chkOnayli.Checked),
                    DbHelper.Param("@Durum", _chkDurum.Checked));
                LoadData(id);
                MessageBox.Show("Hesap bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, "Bu e-posta adresi başka bir hesapta kullanılıyor."), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnOnay_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen onay durumunu değiştirmek için bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsSelectedAnaAdmin())
            {
                MessageBox.Show("Ana yönetici hesabının onayı hiçbir şekilde kaldırılamaz!", "Koruma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool yeniDurum = !_chkOnayli.Checked;
                DbHelper.ExecuteStoredProcedureScalar("sp_Musteri_OnayDegistir", DbHelper.Param("@Id", id), DbHelper.Param("@Onaylandi", yeniDurum));
                LoadData(id);
                MessageBox.Show(yeniDurum ? "Bayi hesabı onaylandı." : "Bayi onayı kaldırıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen silmek için listeden bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsSelectedAnaAdmin())
            {
                MessageBox.Show("Ana yönetici hesabı silinemez!", "Koruma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Müşteriyi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Musteri_Sil", DbHelper.Param("@Id", id));
                LoadData();
                MessageBox.Show("Hesap başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ThemeHelper.FormatDbError(ex, null, "Bu müşteriye ait sipariş/satış bulunduğu için silinemez."), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
