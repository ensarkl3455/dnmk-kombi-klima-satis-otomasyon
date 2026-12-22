using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class SiparislerForm : Form
    {
        private DataGridView _dgvSiparisler, _dgvDetay;
        private TextBox _txtArama, _txtSiparisId, _txtSiparisNo, _txtMusteri, _txtOdeme, _txtAlici, _txtTel, _txtIl, _txtIlce, _txtAdres;
        private ComboBox _cmbDurumFiltre, _cmbDurum;
        private ModernButton _btnIadeOnayla, _btnIadeReddet;
        private int _seciliSiparisId;
        private string _seciliMevcutDurum = "";

        public SiparislerForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Sipariş & İade Yönetimi", 1300, 760);
            InitializeUi();
            LoadSiparisler();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Sipariş, Sevkiyat ve İade Yönetimi", "Gelen siparişleri ve müşteri iade taleplerini inceleyin, yalnızca sipariş durumunu güncelleyin."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12, AutoScroll = true };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("Sipariş No / Müşteri Ara:", 16, 17));
            _txtArama = new TextBox { Location = new Point(214, 14), Width = 220, BorderStyle = BorderStyle.FixedSingle };
            _txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadSiparisler(); } };
            topBar.Controls.Add(_txtArama);

            topBar.Controls.Add(ThemeHelper.CreateLabel("Durum:", 448, 17));
            _cmbDurumFiltre = new ComboBox { Location = new Point(508, 13), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Hazırlanıyor", "Havale/EFT Bekleniyor", "Kargoya Verildi", "Teslim Edildi", "İade Talebi", "İade Onaylandı", "İade Reddedildi", "İptal Edildi" });
            _cmbDurumFiltre.SelectedIndex = 0;
            _cmbDurumFiltre.SelectedIndexChanged += (s, e) => LoadSiparisler();
            topBar.Controls.Add(_cmbDurumFiltre);

            var btnAra = ThemeHelper.CreateButton("Ara / Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 124, 34, 8);
            btnAra.Location = new Point(696, 10);
            btnAra.Click += (s, e) => LoadSiparisler();
            topBar.Controls.Add(btnAra);

            var rightCard = new ModernPanel { Dock = DockStyle.Right, Width = 376, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(rightCard);

            int y = 14;
            rightCard.Controls.Add(new Label
            {
                Text = "Sipariş Durumu Güncelleme",
                UseMnemonic = false,
                Font = ThemeHelper.FontHeading,
                ForeColor = ThemeHelper.PrimaryDark,
                Location = new Point(16, y),
                AutoSize = true
            });
            y += 30;

            rightCard.Controls.Add(ThemeHelper.CreateLabel("Sipariş Durumu *", 16, y));
            _cmbDurum = new ComboBox { Location = new Point(16, y + 19), Width = 326, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI Semibold", 9.5F) };
            _cmbDurum.Items.AddRange(new object[] { "Hazırlanıyor", "Havale/EFT Bekleniyor", "Kargoya Verildi", "Teslim Edildi", "İade Talebi", "İade Onaylandı", "İade Reddedildi", "İptal Edildi" });
            _cmbDurum.SelectedIndex = 0;
            rightCard.Controls.Add(_cmbDurum); y += 52;

            var btnDurumKaydet = ThemeHelper.CreateButton("Sipariş Durumunu Güncelle", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 326, 40, 9);
            btnDurumKaydet.Location = new Point(16, y);
            btnDurumKaydet.Click += BtnDurumGuncelle_Click;
            rightCard.Controls.Add(btnDurumKaydet); y += 48;

            _btnIadeOnayla = ThemeHelper.CreateButton("İadeyi Onayla (Stok İade)", ThemeHelper.Success, ThemeHelper.SuccessDark, 160, 38, 9);
            _btnIadeOnayla.Location = new Point(16, y);
            _btnIadeOnayla.Click += BtnIadeOnayla_Click;
            rightCard.Controls.Add(_btnIadeOnayla);

            _btnIadeReddet = ThemeHelper.CreateButton("İadeyi Reddet", ThemeHelper.Danger, ThemeHelper.DangerDark, 158, 38, 9);
            _btnIadeReddet.Location = new Point(184, y);
            _btnIadeReddet.Click += BtnIadeReddet_Click;
            rightCard.Controls.Add(_btnIadeReddet); y += 52;

            rightCard.Controls.Add(new Panel { Location = new Point(16, y), Size = new Size(326, 1), BackColor = ThemeHelper.BorderLight });
            y += 12;

            rightCard.Controls.Add(new Label
            {
                Text = "Sipariş Bilgileri (Salt Okunur)",
                UseMnemonic = false,
                Font = ThemeHelper.FontBold,
                ForeColor = ThemeHelper.TextMuted,
                Location = new Point(16, y),
                AutoSize = true
            });
            y += 26;

            _txtSiparisId = AddReadOnly(rightCard, "Sipariş ID", ref y);
            _txtSiparisNo = AddReadOnly(rightCard, "Sipariş No", ref y);
            _txtMusteri = AddReadOnly(rightCard, "Müşteri / Bayi", ref y);
            _txtOdeme = AddReadOnly(rightCard, "Ödeme Yöntemi", ref y);
            _txtAlici = AddReadOnly(rightCard, "Alıcı Ad Soyad", ref y);
            _txtTel = AddReadOnly(rightCard, "Telefon", ref y);
            _txtIl = AddReadOnly(rightCard, "İl", ref y);
            _txtIlce = AddReadOnly(rightCard, "İlçe", ref y);
            _txtAdres = AddReadOnly(rightCard, "Teslimat Adresi", ref y, true);

            var leftWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 14, 0) };
            body.Controls.Add(leftWrap); leftWrap.BringToFront();

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 330 };
            leftWrap.Controls.Add(split);

            _dgvSiparisler = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvSiparisler);
            _dgvSiparisler.SelectionChanged += DgvSiparisler_SelectionChanged;
            split.Panel1.Controls.Add(_dgvSiparisler);

            var detayHeader = new ModernPanel { Dock = DockStyle.Top, Height = 44, FillColor = Color.White, CornerRadius = 10 };
            detayHeader.Controls.Add(new Label
            {
                Text = "Seçili Siparişin Ürünleri",
                UseMnemonic = false,
                Font = ThemeHelper.FontHeading,
                ForeColor = ThemeHelper.TextDark,
                Location = new Point(14, 11),
                AutoSize = true
            });

            _dgvDetay = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgvDetay);
            split.Panel2.Controls.Add(_dgvDetay);
            split.Panel2.Controls.Add(detayHeader);
        }

        private TextBox AddReadOnly(Panel parent, string label, ref int y, bool multiline = false)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, 16, y));
            var tb = new TextBox
            {
                Location = new Point(16, y + 18),
                Size = new Size(326, multiline ? 54 : 24),
                Multiline = multiline,
                ReadOnly = true,
                BackColor = ThemeHelper.CanvasBg,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(tb);
            y += multiline ? 78 : 46;
            return tb;
        }

        private void LoadSiparisler(int? selectId = null)
        {
            try
            {
                string durumFiltre = _cmbDurumFiltre.SelectedItem?.ToString();
                _dgvSiparisler.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Siparis_Listele",
                    DbHelper.Param("@Arama", _txtArama.Text.Trim()),
                    DbHelper.Param("@Durum", string.IsNullOrWhiteSpace(durumFiltre) || durumFiltre == "Tümü" ? (object)DBNull.Value : durumFiltre),
                    DbHelper.Param("@MusteriId", DBNull.Value));

                if (_dgvSiparisler.Columns.Contains("MusteriId")) _dgvSiparisler.Columns["MusteriId"].Visible = false;
                ThemeHelper.FitColumnsReadable(_dgvSiparisler);

                if (_dgvSiparisler.Rows.Count == 0)
                {
                    _seciliSiparisId = 0;
                    _seciliMevcutDurum = "";
                    _txtSiparisId.Clear(); _txtSiparisNo.Clear(); _txtMusteri.Clear(); _txtOdeme.Clear();
                    _txtAlici.Clear(); _txtTel.Clear(); _txtIl.Clear(); _txtIlce.Clear(); _txtAdres.Clear();
                    _dgvDetay.DataSource = null;
                    UpdateIadeButtons();
                    return;
                }

                if (selectId.HasValue)
                {
                    foreach (DataGridViewRow row in _dgvSiparisler.Rows)
                    {
                        if (ThemeHelper.SafeInt(row.Cells["Id"].Value) == selectId.Value)
                        {
                            _dgvSiparisler.ClearSelection();
                            row.Selected = true;
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (cell.Visible) { _dgvSiparisler.CurrentCell = cell; break; }
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDetaylar(int id)
        {
            try
            {
                _dgvDetay.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_SiparisDetay_Listele", DbHelper.Param("@SiparisId", id));
                if (_dgvDetay.Columns.Contains("SiparisId")) _dgvDetay.Columns["SiparisId"].Visible = false;
                if (_dgvDetay.Columns.Contains("UrunId")) _dgvDetay.Columns["UrunId"].Visible = false;
                ThemeHelper.FitColumnsReadable(_dgvDetay);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş ürünleri yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateIadeButtons()
        {
            bool iadeBekliyor = _seciliSiparisId > 0 && _seciliMevcutDurum.Equals("İade Talebi", StringComparison.OrdinalIgnoreCase);
            _btnIadeOnayla.Enabled = iadeBekliyor;
            _btnIadeReddet.Enabled = iadeBekliyor;
            _btnIadeOnayla.Invalidate();
            _btnIadeReddet.Invalidate();
        }

        private void DgvSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvSiparisler.CurrentRow == null) return;
            var r = _dgvSiparisler.CurrentRow;
            _seciliSiparisId = ThemeHelper.SafeInt(r.Cells["Id"].Value);
            _txtSiparisId.Text = _seciliSiparisId.ToString();
            _txtSiparisNo.Text = r.Cells["SiparisNo"].Value?.ToString() ?? "";
            string musAd = _dgvSiparisler.Columns.Contains("MusteriAdi") ? r.Cells["MusteriAdi"].Value?.ToString() ?? "" : "";
            string firma = _dgvSiparisler.Columns.Contains("FirmaAdi") ? r.Cells["FirmaAdi"].Value?.ToString() ?? "" : "";
            _txtMusteri.Text = string.IsNullOrWhiteSpace(firma) ? musAd : $"{musAd} ({firma})";
            _txtOdeme.Text = r.Cells["OdemeYontemi"].Value?.ToString() ?? "";
            _seciliMevcutDurum = r.Cells["Durum"].Value?.ToString() ?? "Hazırlanıyor";
            _cmbDurum.SelectedItem = _cmbDurum.Items.Contains(_seciliMevcutDurum) ? _seciliMevcutDurum : "Hazırlanıyor";
            _txtAlici.Text = r.Cells["AliciAdSoyad"].Value?.ToString() ?? "";
            _txtTel.Text = r.Cells["Telefon"].Value?.ToString() ?? "";
            _txtIl.Text = r.Cells["Il"].Value?.ToString() ?? "";
            _txtIlce.Text = r.Cells["Ilce"].Value?.ToString() ?? "";
            _txtAdres.Text = r.Cells["TeslimatAdresi"].Value?.ToString() ?? "";
            UpdateIadeButtons();
            LoadDetaylar(_seciliSiparisId);
        }

        private void BtnDurumGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisId <= 0)
            {
                MessageBox.Show("Lütfen durumunu güncellemek için bir sipariş seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string yeniDurum = _cmbDurum.SelectedItem?.ToString() ?? "Hazırlanıyor";
            if (yeniDurum == "İade Onaylandı" && _seciliMevcutDurum != "İade Onaylandı")
            {
                BtnIadeOnayla_Click(sender, e);
                return;
            }
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Siparis_DurumGuncelle",
                    DbHelper.Param("@Id", _seciliSiparisId),
                    DbHelper.Param("@Durum", yeniDurum));
                LoadSiparisler(_seciliSiparisId);
                MessageBox.Show($"Sipariş durumu '{yeniDurum}' olarak güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durum güncellenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIadeOnayla_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisId <= 0) return;
            if (MessageBox.Show("Bu siparişin iadesini onaylamak istiyor musunuz?\nSiparişteki ürünlerin stokları otomatik olarak iade edilecek ve fatura 'İade' durumuna alınacaktır.", "İade Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Siparis_IadeOnayla", DbHelper.Param("@SiparisId", _seciliSiparisId));
                LoadSiparisler(_seciliSiparisId);
                MessageBox.Show("İade onaylandı, ürün stokları geri eklendi ve fatura durumu güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade onaylanamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnIadeReddet_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisId <= 0) return;
            if (MessageBox.Show("Seçili siparişin iade talebini reddetmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Siparis_DurumGuncelle",
                    DbHelper.Param("@Id", _seciliSiparisId),
                    DbHelper.Param("@Durum", "İade Reddedildi"));
                LoadSiparisler(_seciliSiparisId);
                MessageBox.Show("İade talebi reddedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
