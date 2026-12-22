using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Models;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class MusteriAnaForm : Form
    {
        private readonly SessionUser _user;
        private readonly bool _fromAdmin;
        public bool LogoutRequested { get; private set; }
        public bool ReturnToAdminRequested { get; private set; }

        private Panel _contentHost;
        private Label _lblCurrency;
        private Label _lblUserName;
        private Label _lblUserFirm;
        private ModernButton _btnSepetNav;
        private readonly List<ModernButton> _navButtons = new List<ModernButton>();

        private int? _filterKatId;
        private int? _filterMarkaId;
        private string _filterArama = "";
        private string _filterTur = "Tümü";

        public MusteriAnaForm(SessionUser user, bool fromAdmin)
        {
            _user = user;
            _fromAdmin = fromAdmin;
            ThemeHelper.StyleForm(this, "DNMK Kombi & Klima — Yedek Parça Bayi Portalı", 1340, 820);
            InitializeShell();
            ShowProductsView();
            RefreshCartBadge();
            _ = LoadRatesAsync();
        }

        private async Task LoadRatesAsync()
        {
            await LiveCurrencyService.RefreshAsync();
            if (!IsDisposed && _lblCurrency != null)
            {
                try
                {
                    Invoke(new Action(() =>
                    {
                        _lblCurrency.Text = $"USD: {LiveCurrencyService.UsdRate:N2} ₺   •   EUR: {LiveCurrencyService.EurRate:N2} ₺";
                    }));
                }
                catch { }
            }
        }

        private void InitializeShell()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 248,
                BackColor = ThemeHelper.SidebarBg
            };
            Controls.Add(sidebar);

            var picLogo = new PictureBox
            {
                Image = ImageHelper.LoadLogo(true),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(18, 16),
                Size = new Size(212, 62),
                BackColor = Color.Transparent
            };
            sidebar.Controls.Add(picLogo);

            var userCard = new ModernPanel
            {
                Location = new Point(14, 88),
                Size = new Size(220, 62),
                FillColor = ThemeHelper.SidebarHover,
                BorderThickness = 0,
                CornerRadius = 10
            };
            _lblUserName = new Label
            {
                Text = _user.AdSoyad,
                UseMnemonic = false,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F),
                Location = new Point(10, 10),
                Size = new Size(200, 20)
            };
            userCard.Controls.Add(_lblUserName);
            _lblUserFirm = new Label
            {
                Text = string.IsNullOrWhiteSpace(_user.FirmaAdi) ? _user.Eposta : _user.FirmaAdi,
                UseMnemonic = false,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8F),
                Location = new Point(10, 32),
                Size = new Size(200, 18)
            };
            userCard.Controls.Add(_lblUserFirm);
            sidebar.Controls.Add(userCard);

            int ny = 166;
            var btnMagaza = AddNavBtn(sidebar, "Mağaza & Ürünler", ref ny, () => { _filterKatId = null; _filterMarkaId = null; _filterArama = ""; ShowProductsView(); });
            AddNavBtn(sidebar, "Kategoriler", ref ny, ShowCategoriesView);
            AddNavBtn(sidebar, "Markalar", ref ny, ShowBrandsView);
            _btnSepetNav = AddNavBtn(sidebar, "Sepetim (0)", ref ny, ShowCartView);
            AddNavBtn(sidebar, "Siparişlerim", ref ny, ShowOrdersView);
            AddNavBtn(sidebar, "Arıza Kodu Teşhis", ref ny, ShowDiagnosticView);
            AddNavBtn(sidebar, "PDF Katalog", ref ny, ShowCatalogView);
            AddNavBtn(sidebar, "Öneri & Şikayet", ref ny, ShowFeedbackView);
            AddNavBtn(sidebar, "Hesap Ayarları", ref ny, ShowProfileView);

            _lblCurrency = new Label
            {
                Text = $"USD: {LiveCurrencyService.UsdRate:N2} ₺   •   EUR: {LiveCurrencyService.EurRate:N2} ₺",
                ForeColor = Color.FromArgb(125, 211, 252),
                Font = new Font("Segoe UI Semibold", 8.5F),
                Location = new Point(16, Height - 155),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Size = new Size(220, 24)
            };
            sidebar.Controls.Add(_lblCurrency);

            if (_fromAdmin)
            {
                var btnAdminBack = ThemeHelper.CreateButton("Yönetici Paneline Dön", ThemeHelper.Warning, ThemeHelper.WarningDark, 216, 36, 9);
                btnAdminBack.Location = new Point(16, Height - 122);
                btnAdminBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                btnAdminBack.Click += (s, e) => { ReturnToAdminRequested = true; Close(); };
                sidebar.Controls.Add(btnAdminBack);
            }

            var btnLogout = ThemeHelper.CreateButton("Çıkış Yap / Hesap Değiştir", Color.FromArgb(51, 65, 85), ThemeHelper.Danger, 216, 36, 9);
            btnLogout.Location = new Point(16, Height - 78);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += (s, e) => { LogoutRequested = true; Close(); };
            sidebar.Controls.Add(btnLogout);

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.CanvasBg
            };
            Controls.Add(_contentHost);
            _contentHost.BringToFront();

            SetActiveNav(btnMagaza);
        }

        private ModernButton AddNavBtn(Panel sidebar, string text, ref int y, Action onClick)
        {
            var btn = new ModernButton
            {
                Text = text,
                BaseColor = Color.Transparent,
                HoverColor = ThemeHelper.SidebarHover,
                ForeColor = Color.FromArgb(226, 232, 240),
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(14, y),
                Size = new Size(220, 40),
                CornerRadius = 10,
                Padding = new Padding(8, 0, 0, 0)
            };
            btn.Click += (s, e) => { SetActiveNav(btn); onClick(); };
            sidebar.Controls.Add(btn);
            _navButtons.Add(btn);
            y += 45;
            return btn;
        }

        private void SetActiveNav(ModernButton active)
        {
            foreach (var b in _navButtons)
            {
                bool isSel = b == active;
                b.BaseColor = isSel ? ThemeHelper.SidebarActive : Color.Transparent;
                b.HoverColor = isSel ? ThemeHelper.PrimaryDark : ThemeHelper.SidebarHover;
                b.ForeColor = isSel ? Color.White : Color.FromArgb(203, 213, 225);
                b.Invalidate();
            }
        }

        private void RefreshCartBadge()
        {
            try
            {
                var dt = DbHelper.ExecuteStoredProcedureTable("sp_Sepet_Listele", DbHelper.Param("@MusteriId", _user.Id));
                int toplamAdet = 0;
                foreach (DataRow r in dt.Rows) toplamAdet += Convert.ToInt32(r["Adet"]);
                _btnSepetNav.Text = $"Sepetim ({toplamAdet})";
                _btnSepetNav.Invalidate();
            }
            catch { }
        }

        private void ClearContent()
        {
            _contentHost.SuspendLayout();
            _contentHost.Controls.Clear();
            _contentHost.ResumeLayout();
        }

        private void ShowProductsView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Yedek Parça Mağazası", "Orijinal uyumlu kombi & klima yedek parçalarını inceleyin, bayiye özel fiyatlarla sepete ekleyin."));

            var filterBar = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = ThemeHelper.CanvasBg, Padding = new Padding(20, 12, 20, 8) };
            _contentHost.Controls.Add(filterBar);
            filterBar.BringToFront();

            var txtAra = new TextBox { Location = new Point(22, 16), Size = new Size(250, 28), Font = new Font("Segoe UI", 10F), Text = _filterArama, BorderStyle = BorderStyle.FixedSingle };
            filterBar.Controls.Add(txtAra);

            var cmbTur = new ComboBox { Location = new Point(284, 16), Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Tümü", "Kombi", "Klima", "Diger" });
            cmbTur.SelectedItem = _filterTur;
            filterBar.Controls.Add(cmbTur);

            var cmbKat = new ComboBox { Location = new Point(410, 16), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            var dtKat = DbHelper.ExecuteStoredProcedureTable("sp_Kategori_Listele");
            var rAllKat = dtKat.NewRow(); rAllKat["Id"] = 0; rAllKat["KategoriAd"] = "Tüm Kategoriler"; dtKat.Rows.InsertAt(rAllKat, 0);
            cmbKat.DataSource = dtKat; cmbKat.DisplayMember = "KategoriAd"; cmbKat.ValueMember = "Id";
            if (_filterKatId.HasValue) cmbKat.SelectedValue = _filterKatId.Value;
            filterBar.Controls.Add(cmbKat);

            var cmbMarka = new ComboBox { Location = new Point(622, 16), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
            var dtMar = DbHelper.ExecuteStoredProcedureTable("sp_Marka_Listele");
            var rAllMar = dtMar.NewRow(); rAllMar["Id"] = 0; rAllMar["MarkaAdi"] = "Tüm Markalar"; dtMar.Rows.InsertAt(rAllMar, 0);
            cmbMarka.DataSource = dtMar; cmbMarka.DisplayMember = "MarkaAdi"; cmbMarka.ValueMember = "Id";
            if (_filterMarkaId.HasValue) cmbMarka.SelectedValue = _filterMarkaId.Value;
            filterBar.Controls.Add(cmbMarka);

            var chkStok = new CheckBox { Text = "Stokta", Location = new Point(798, 18), AutoSize = true, Font = ThemeHelper.FontSmall };
            filterBar.Controls.Add(chkStok);

            var btnFiltre = ThemeHelper.CreateButton("Filtrele", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 96, 32, 8);
            btnFiltre.Location = new Point(868, 13);
            filterBar.Controls.Add(btnFiltre);

            var btnSifirla = ThemeHelper.CreateButton("Sıfırla", ThemeHelper.Slate, ThemeHelper.SlateDark, 80, 32, 8);
            btnSifirla.Location = new Point(972, 13);
            filterBar.Controls.Add(btnSifirla);

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(18, 6, 18, 18),
                BackColor = ThemeHelper.CanvasBg
            };
            _contentHost.Controls.Add(flow);
            flow.BringToFront();

            void RenderCards()
            {
                flow.SuspendLayout();
                flow.Controls.Clear();

                int katVal = cmbKat.SelectedValue != null ? Convert.ToInt32(cmbKat.SelectedValue) : 0;
                int marVal = cmbMarka.SelectedValue != null ? Convert.ToInt32(cmbMarka.SelectedValue) : 0;
                string turVal = cmbTur.SelectedItem?.ToString() ?? "Tümü";

                var dt = DbHelper.ExecuteStoredProcedureTable("sp_Urun_Listele",
                    DbHelper.Param("@Arama", txtAra.Text.Trim()),
                    DbHelper.Param("@KategoriId", katVal),
                    DbHelper.Param("@MarkaId", marVal),
                    DbHelper.Param("@UrunTuru", turVal),
                    DbHelper.Param("@SadeceAktifler", true),
                    DbHelper.Param("@SadeceStokta", chkStok.Checked));

                if (dt.Rows.Count == 0)
                {
                    flow.Controls.Add(new Label
                    {
                        Text = "Aramanızla eşleşen aktif ürün bulunamadı.",
                        Font = ThemeHelper.FontHeading,
                        ForeColor = ThemeHelper.TextMuted,
                        Padding = new Padding(20),
                        AutoSize = true
                    });
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        flow.Controls.Add(BuildProductCard(row));
                    }
                }
                flow.ResumeLayout();
            }

            btnFiltre.Click += (s, e) => RenderCards();
            txtAra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RenderCards(); };
            btnSifirla.Click += (s, e) => { txtAra.Clear(); cmbTur.SelectedIndex = 0; cmbKat.SelectedIndex = 0; cmbMarka.SelectedIndex = 0; chkStok.Checked = false; RenderCards(); };

            RenderCards();
        }

        private Control BuildProductCard(DataRow row)
        {
            int urunId = Convert.ToInt32(row["Id"]);
            int katId = Convert.ToInt32(row["KategoriId"]);
            string ad = row["UrunAdi"].ToString();
            string kod = row["ParcaKodu"].ToString();
            string marka = row["MarkaAdi"].ToString();
            string foto = row["FotografYolu"] != DBNull.Value ? row["FotografYolu"].ToString() : "";
            decimal fiyat = LiveCurrencyService.ConvertToTry(Convert.ToDecimal(row["Fiyat"]), row["ParaBirimi"]?.ToString());
            int stok = Convert.ToInt32(row["StokMiktari"]);

            int iskonto = Math.Max(Convert.ToInt32(row["IskontoOrani"]), Convert.ToInt32(row["KategoriIskonto"]));
            if (_user.IskontoOrani > iskonto) iskonto = _user.IskontoOrani;
            decimal netFiyat = iskonto > 0 ? Math.Round(fiyat * (1m - iskonto / 100m), 2) : fiyat;

            var card = new ModernPanel
            {
                Size = new Size(246, 336),
                Margin = new Padding(8),
                FillColor = Color.White,
                CornerRadius = 14
            };

            var imgPanel = new Panel { Location = new Point(10, 10), Size = new Size(226, 150), BackColor = Color.FromArgb(248, 250, 252) };
            var pic = new PictureBox
            {
                Image = ImageHelper.LoadImage(foto, ad, 210, 140),
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };
            pic.Click += (s, e) => OpenDetail(row);
            imgPanel.Controls.Add(pic);
            card.Controls.Add(imgPanel);

            if (iskonto > 0)
            {
                var badge = new Label
                {
                    Text = $"%{iskonto} İNDİRİM",
                    BackColor = ThemeHelper.Success,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI Semibold", 7.5F),
                    Location = new Point(16, 16),
                    AutoSize = true,
                    Padding = new Padding(6, 2, 6, 2)
                };
                card.Controls.Add(badge);
                badge.BringToFront();
            }

            card.Controls.Add(new Label
            {
                Text = $"{marka}  •  {kod}",
                UseMnemonic = false,
                ForeColor = ThemeHelper.Primary,
                Font = new Font("Segoe UI Semibold", 8F),
                Location = new Point(12, 168),
                Size = new Size(222, 18)
            });

            var lblAd = new Label
            {
                Text = ad,
                UseMnemonic = false,
                ForeColor = ThemeHelper.TextDark,
                Font = new Font("Segoe UI Semibold", 8.5F),
                Location = new Point(12, 186),
                Size = new Size(222, 46),
                Cursor = Cursors.Hand
            };
            lblAd.Click += (s, e) => OpenDetail(row);
            card.Controls.Add(lblAd);

            card.Controls.Add(new Label
            {
                Text = stok > 0 ? $"Stok: {stok} Adet" : "Tükendi",
                ForeColor = stok > 0 ? ThemeHelper.SuccessDark : ThemeHelper.Danger,
                Font = new Font("Segoe UI", 8F),
                Location = new Point(12, 234),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = $"{netFiyat:N2} ₺",
                ForeColor = ThemeHelper.SidebarBg,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                Location = new Point(12, 250),
                AutoSize = true
            });

            var btnIncele = ThemeHelper.CreateButton("İncele", Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), 98, 34, 8);
            btnIncele.ForeColor = ThemeHelper.TextDark;
            btnIncele.Location = new Point(12, 290);
            btnIncele.Click += (s, e) => OpenDetail(row);
            card.Controls.Add(btnIncele);

            var btnSepet = ThemeHelper.CreateButton("Sepete Ekle", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 118, 34, 8);
            btnSepet.Location = new Point(116, 290);
            btnSepet.Enabled = stok > 0;
            btnSepet.Click += (s, e) =>
            {
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Ekle",
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@UrunId", urunId),
                        DbHelper.Param("@Adet", 1));
                    RefreshCartBadge();
                    MessageBox.Show($"'{ad}' sepetinize eklendi.", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            card.Controls.Add(btnSepet);

            return card;
        }

        private void OpenDetail(DataRow row)
        {
            using (var dlg = new UrunDetayForm(row, _user))
            {
                dlg.ShowDialog(this);
                if (dlg.AddedToCart) RefreshCartBadge();
            }
        }

        private void ShowCategoriesView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Ürün Kategorileri", "Kombi, klima ve diğer yedek parça kategorilerinden seçim yapın."));

            var bar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(bar); bar.BringToFront();

            var cmbTur = new ComboBox { Location = new Point(22, 13), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Tümü", "Kombi", "Klima", "Diger" });
            cmbTur.SelectedIndex = 0;
            bar.Controls.Add(cmbTur);

            var txtAra = new TextBox { Location = new Point(184, 14), Width = 240, BorderStyle = BorderStyle.FixedSingle };
            bar.Controls.Add(txtAra);

            var btnAra = ThemeHelper.CreateButton("Filtrele", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 96, 30, 8);
            btnAra.Location = new Point(436, 11);
            bar.Controls.Add(btnAra);

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18, 6, 18, 18), BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(flow); flow.BringToFront();

            void LoadCats()
            {
                flow.SuspendLayout();
                flow.Controls.Clear();
                var dt = DbHelper.ExecuteStoredProcedureTable("sp_Kategori_Listele",
                    DbHelper.Param("@Arama", txtAra.Text.Trim()),
                    DbHelper.Param("@Tur", cmbTur.SelectedItem?.ToString()));

                foreach (DataRow r in dt.Rows)
                {
                    int katId = Convert.ToInt32(r["Id"]);
                    string ad = r["KategoriAd"].ToString();
                    string tur = r["Tur"].ToString();
                    string resim = r["ResimYolu"] != DBNull.Value ? r["ResimYolu"].ToString() : "";
                    int adet = Convert.ToInt32(r["UrunSayisi"]);

                    var card = new ModernPanel { Size = new Size(195, 200), Margin = new Padding(8), FillColor = Color.White, CornerRadius = 12, Cursor = Cursors.Hand };
                    var pic = new PictureBox
                    {
                        Image = ImageHelper.LoadImage(resim, ad, 170, 115),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Location = new Point(12, 10),
                        Size = new Size(171, 116),
                        Cursor = Cursors.Hand
                    };
                    var lblAd = new Label { Text = ad, UseMnemonic = false, Font = new Font("Segoe UI Semibold", 9.5F), ForeColor = ThemeHelper.TextDark, Location = new Point(10, 134), Size = new Size(175, 36), TextAlign = ContentAlignment.TopCenter, Cursor = Cursors.Hand };
                    var lblInfo = new Label { Text = $"{tur}  •  {adet} Ürün", UseMnemonic = false, Font = ThemeHelper.FontSmall, ForeColor = ThemeHelper.Primary, Location = new Point(10, 172), Size = new Size(175, 20), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };

                    EventHandler openCat = (s, e) => { _filterKatId = katId; _filterMarkaId = null; _filterArama = ""; SetActiveNav(_navButtons[0]); ShowProductsView(); };
                    card.Click += openCat; pic.Click += openCat; lblAd.Click += openCat; lblInfo.Click += openCat;

                    card.Controls.AddRange(new Control[] { pic, lblAd, lblInfo });
                    flow.Controls.Add(card);
                }
                flow.ResumeLayout();
            }

            btnAra.Click += (s, e) => LoadCats();
            txtAra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadCats(); } };
            cmbTur.SelectedIndexChanged += (s, e) => LoadCats();
            LoadCats();
        }

        private void ShowBrandsView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Kombi & Klima Markaları", "Çalıştığınız markayı arayabilir veya seçerek uyumlu yedek parçaları listeleyebilirsiniz."));

            var bar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(bar); bar.BringToFront();

            bar.Controls.Add(ThemeHelper.CreateLabel("Marka Ara:", 22, 17));
            var txtAra = new TextBox { Location = new Point(108, 14), Width = 250, BorderStyle = BorderStyle.FixedSingle };
            bar.Controls.Add(txtAra);

            var btnAra = ThemeHelper.CreateButton("Filtrele", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 96, 30, 8);
            btnAra.Location = new Point(370, 11);
            bar.Controls.Add(btnAra);

            var btnTumu = ThemeHelper.CreateButton("Tümü", ThemeHelper.Slate, ThemeHelper.SlateDark, 80, 30, 8);
            btnTumu.Location = new Point(474, 11);
            bar.Controls.Add(btnTumu);

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18, 6, 18, 18), BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(flow); flow.BringToFront();

            void LoadBrands()
            {
                flow.SuspendLayout();
                flow.Controls.Clear();
                try
                {
                    var dt = DbHelper.ExecuteStoredProcedureTable("sp_Marka_Listele", DbHelper.Param("@Arama", txtAra.Text.Trim()));
                    if (dt.Rows.Count == 0)
                    {
                        flow.Controls.Add(new Label
                        {
                            Text = "Aramanızla eşleşen marka bulunamadı.",
                            UseMnemonic = false,
                            Font = ThemeHelper.FontHeading,
                            ForeColor = ThemeHelper.TextMuted,
                            Padding = new Padding(16),
                            AutoSize = true
                        });
                    }
                    else
                    {
                        foreach (DataRow r in dt.Rows)
                        {
                            int marId = ThemeHelper.SafeInt(r["Id"]);
                            string ad = r["MarkaAdi"].ToString();
                            string logo = r["LogoResim"] != DBNull.Value ? r["LogoResim"].ToString() : "";
                            int adet = ThemeHelper.SafeInt(r["UrunSayisi"]);

                            var card = new ModernPanel { Size = new Size(185, 165), Margin = new Padding(8), FillColor = Color.White, CornerRadius = 12, Cursor = Cursors.Hand };
                            var pic = new PictureBox
                            {
                                Image = ImageHelper.LoadImage(logo, ad, 155, 85),
                                SizeMode = PictureBoxSizeMode.Zoom,
                                Location = new Point(14, 14),
                                Size = new Size(157, 86),
                                Cursor = Cursors.Hand
                            };
                            var lblAd = new Label { Text = ad, UseMnemonic = false, Font = new Font("Segoe UI Semibold", 10F), ForeColor = ThemeHelper.TextDark, Location = new Point(10, 108), Size = new Size(165, 24), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
                            var lblAdet = new Label { Text = $"{adet} Ürün", UseMnemonic = false, Font = ThemeHelper.FontSmall, ForeColor = ThemeHelper.TextMuted, Location = new Point(10, 134), Size = new Size(165, 20), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };

                            EventHandler openBrand = (s, e) => { _filterMarkaId = marId; _filterKatId = null; _filterArama = ""; SetActiveNav(_navButtons[0]); ShowProductsView(); };
                            card.Click += openBrand; pic.Click += openBrand; lblAd.Click += openBrand; lblAdet.Click += openBrand;

                            card.Controls.AddRange(new Control[] { pic, lblAd, lblAdet });
                            flow.Controls.Add(card);
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Markalar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                flow.ResumeLayout();
            }

            btnAra.Click += (s, e) => LoadBrands();
            btnTumu.Click += (s, e) => { txtAra.Clear(); LoadBrands(); };
            txtAra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadBrands(); } };
            LoadBrands();
        }

        private void ShowCartView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Sepetim", "Sepetinizdeki ürünleri güncelleyebilir veya sipariş adımına geçebilirsiniz."));

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) };
            _contentHost.Controls.Add(container); container.BringToFront();

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgv);

            var bottomBar = new ModernPanel { Dock = DockStyle.Bottom, Height = 82, FillColor = Color.White, CornerRadius = 12, Padding = new Padding(16, 18, 16, 18) };
            var lblTotal = new Label { Location = new Point(20, 26), AutoSize = true, UseMnemonic = false, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = ThemeHelper.SidebarBg };
            var btnFlow = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 610, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 2, 0, 0) };
            var btnOdeme = ThemeHelper.CreateButton("Ödemeye Geç", ThemeHelper.Success, ThemeHelper.SuccessDark, 156, 40, 10);
            btnOdeme.Margin = new Padding(8, 0, 0, 0);
            var btnTemizle = ThemeHelper.CreateButton("Sepeti Temizle", ThemeHelper.Slate, ThemeHelper.SlateDark, 128, 38, 8);
            btnTemizle.Margin = new Padding(8, 1, 0, 0);
            var btnSil = ThemeHelper.CreateButton("Kaldır", ThemeHelper.Danger, ThemeHelper.DangerDark, 92, 38, 8);
            btnSil.Margin = new Padding(8, 1, 0, 0);
            var btnAzalt = ThemeHelper.CreateButton("-1 Adet", ThemeHelper.Warning, ThemeHelper.WarningDark, 92, 38, 8);
            btnAzalt.Margin = new Padding(8, 1, 0, 0);
            var btnArtir = ThemeHelper.CreateButton("+1 Adet", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 92, 38, 8);
            btnArtir.Margin = new Padding(8, 1, 0, 0);

            btnFlow.Controls.AddRange(new Control[] { btnOdeme, btnTemizle, btnSil, btnAzalt, btnArtir });
            bottomBar.Controls.Add(lblTotal);
            bottomBar.Controls.Add(btnFlow);
            container.Controls.Add(dgv);
            container.Controls.Add(bottomBar);

            DataTable currentCart = null;

            void LoadCart()
            {
                try
                {
                    currentCart = DbHelper.ExecuteStoredProcedureTable("sp_Sepet_Listele", DbHelper.Param("@MusteriId", _user.Id));
                    var viewDt = new DataTable();
                    viewDt.Columns.Add("SepetId", typeof(int));
                    viewDt.Columns.Add("Parça Kodu");
                    viewDt.Columns.Add("Ürün Adı");
                    viewDt.Columns.Add("Marka");
                    viewDt.Columns.Add("Adet", typeof(int));
                    viewDt.Columns.Add("İskonto (%)");
                    viewDt.Columns.Add("Birim Fiyat (₺)", typeof(decimal));
                    viewDt.Columns.Add("Ara Toplam (₺)", typeof(decimal));

                    decimal grand = 0;
                    foreach (DataRow r in currentCart.Rows)
                    {
                        int urunId = ThemeHelper.SafeInt(r["UrunId"]);
                        int katId = ThemeHelper.SafeInt(r["KategoriId"]);
                        decimal listeBirim = LiveCurrencyService.ConvertToTry(ThemeHelper.SafeDecimal(r["Fiyat"]), r["ParaBirimi"]?.ToString());
                        int iskonto = 0;
                        try
                        {
                            var dtIsk = DbHelper.ExecuteStoredProcedureTable("sp_Iskonto_Hesapla",
                                DbHelper.Param("@MusteriId", _user.Id),
                                DbHelper.Param("@UrunId", urunId),
                                DbHelper.Param("@KategoriId", katId));
                            if (dtIsk.Rows.Count > 0) iskonto = ThemeHelper.SafeInt(dtIsk.Rows[0]["IskontoOrani"]);
                        }
                        catch { }

                        decimal birim = iskonto > 0 ? Math.Round(listeBirim * (1m - iskonto / 100m), 2) : listeBirim;
                        int adet = ThemeHelper.SafeInt(r["Adet"], 1);
                        decimal ara = birim * adet;
                        grand += ara;
                        viewDt.Rows.Add(ThemeHelper.SafeInt(r["SepetId"]), r["ParcaKodu"], r["UrunAdi"], r["MarkaAdi"], adet, iskonto > 0 ? $"%{iskonto}" : "-", birim, ara);
                    }

                    dgv.DataSource = viewDt;
                    if (dgv.Columns.Contains("SepetId")) dgv.Columns["SepetId"].Visible = false;
                    ThemeHelper.FitColumnsReadable(dgv);
                    lblTotal.Text = $"Genel Toplam: {grand:N2} ₺";
                    btnOdeme.Enabled = currentCart.Rows.Count > 0;
                    RefreshCartBadge();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sepet yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            btnArtir.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                try
                {
                    int id = ThemeHelper.SafeInt(dgv.CurrentRow.Cells["SepetId"].Value);
                    int adet = ThemeHelper.SafeInt(dgv.CurrentRow.Cells["Adet"].Value) + 1;
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_AdetGuncelle", DbHelper.Param("@SepetId", id), DbHelper.Param("@MusteriId", _user.Id), DbHelper.Param("@Adet", adet));
                    LoadCart();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };

            btnAzalt.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                try
                {
                    int id = ThemeHelper.SafeInt(dgv.CurrentRow.Cells["SepetId"].Value);
                    int adet = ThemeHelper.SafeInt(dgv.CurrentRow.Cells["Adet"].Value) - 1;
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_AdetGuncelle", DbHelper.Param("@SepetId", id), DbHelper.Param("@MusteriId", _user.Id), DbHelper.Param("@Adet", adet));
                    LoadCart();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                try
                {
                    int id = ThemeHelper.SafeInt(dgv.CurrentRow.Cells["SepetId"].Value);
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Sil", DbHelper.Param("@SepetId", id), DbHelper.Param("@MusteriId", _user.Id));
                    LoadCart();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            btnTemizle.Click += (s, e) =>
            {
                if (currentCart == null || currentCart.Rows.Count == 0) return;
                if (MessageBox.Show("Sepetinizdeki tüm ürünleri temizlemek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Temizle", DbHelper.Param("@MusteriId", _user.Id));
                    LoadCart();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            btnOdeme.Click += (s, e) =>
            {
                if (currentCart == null || currentCart.Rows.Count == 0) return;
                using (var odeme = new OdemeForm(_user, currentCart))
                {
                    if (odeme.ShowDialog(this) == DialogResult.OK && odeme.OrderCompleted)
                    {
                        LoadCart();
                        ShowOrdersView();
                    }
                }
            };

            LoadCart();
        }

        private void ShowOrdersView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Siparişlerim & İade Talepleri", "Geçmiş siparişlerinizi takip edin, tek tıkla tekrarlayın veya iade talebi oluşturun."));

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) };
            _contentHost.Controls.Add(container); container.BringToFront();

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 300 };
            container.Controls.Add(split);

            var dgvOrders = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgvOrders);
            split.Panel1.Controls.Add(dgvOrders);

            var detailTop = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8) };
            detailTop.Controls.Add(new Label { Text = "Seçili Sipariş Ürünleri", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(12, 14), AutoSize = true });

            var btnFlow = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 470, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 1, 0, 0) };
            var btnTekrar = ThemeHelper.CreateButton("Bu Siparişi Tekrarla (Sepete Aktar)", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 248, 36, 8);
            btnTekrar.Margin = new Padding(8, 0, 0, 0);
            var btnIade = ThemeHelper.CreateButton("İade Talebi Oluştur", ThemeHelper.Danger, ThemeHelper.DangerDark, 174, 36, 8);
            btnIade.Margin = new Padding(8, 0, 0, 0);
            btnFlow.Controls.AddRange(new Control[] { btnTekrar, btnIade });
            detailTop.Controls.Add(btnFlow);

            var dgvDetail = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgvDetail);
            split.Panel2.Controls.Add(dgvDetail);
            split.Panel2.Controls.Add(detailTop);

            int selectedOrderId = 0;
            string selectedOrderNo = "";
            string selectedOrderDurum = "";

            void LoadOrders()
            {
                try
                {
                    dgvOrders.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Siparis_Listele",
                        DbHelper.Param("@Arama", DBNull.Value),
                        DbHelper.Param("@Durum", DBNull.Value),
                        DbHelper.Param("@MusteriId", _user.Id));
                    if (dgvOrders.Columns.Contains("MusteriId")) dgvOrders.Columns["MusteriId"].Visible = false;
                    ThemeHelper.FitColumnsReadable(dgvOrders);
                }
                catch (Exception ex) { MessageBox.Show("Siparişler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }

            dgvOrders.SelectionChanged += (s, e) =>
            {
                if (dgvOrders.CurrentRow == null) return;
                selectedOrderId = ThemeHelper.SafeInt(dgvOrders.CurrentRow.Cells["Id"].Value);
                selectedOrderNo = dgvOrders.CurrentRow.Cells["SiparisNo"].Value?.ToString() ?? "";
                selectedOrderDurum = dgvOrders.CurrentRow.Cells["Durum"].Value?.ToString() ?? "";
                if (selectedOrderId <= 0) return;
                try
                {
                    dgvDetail.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_SiparisDetay_Listele", DbHelper.Param("@SiparisId", selectedOrderId));
                    if (dgvDetail.Columns.Contains("SiparisId")) dgvDetail.Columns["SiparisId"].Visible = false;
                    if (dgvDetail.Columns.Contains("UrunId")) dgvDetail.Columns["UrunId"].Visible = false;
                    ThemeHelper.FitColumnsReadable(dgvDetail);
                }
                catch { }
            };

            btnIade.Click += (s, e) =>
            {
                if (selectedOrderId <= 0)
                {
                    MessageBox.Show("Lütfen iade talebi oluşturmak için bir sipariş seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (selectedOrderDurum == "İade Talebi" || selectedOrderDurum == "İade Onaylandı" || selectedOrderDurum == "İptal Edildi")
                {
                    MessageBox.Show($"Bu sipariş şu anda '{selectedOrderDurum}' durumundadır. Yeni iade talebi oluşturulamaz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string neden = PromptIadeNedeni(selectedOrderNo);
                if (neden == null) return;

                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Siparis_IadeTalepEt",
                        DbHelper.Param("@SiparisId", selectedOrderId),
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@IadeNedeni", neden));
                    LoadOrders();
                    MessageBox.Show($"'{selectedOrderNo}' numaralı siparişiniz için iade talebiniz oluşturuldu.\nYönetici onayından sonra iade işleminiz tamamlanacaktır.", "İade Talebi Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İade talebi oluşturulamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnTekrar.Click += (s, e) =>
            {
                if (selectedOrderId <= 0) return;
                try
                {
                    var dtDet = DbHelper.ExecuteStoredProcedureTable("sp_SiparisDetay_Listele", DbHelper.Param("@SiparisId", selectedOrderId));
                    int eklenen = 0;
                    foreach (DataRow r in dtDet.Rows)
                    {
                        try
                        {
                            DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Ekle",
                                DbHelper.Param("@MusteriId", _user.Id),
                                DbHelper.Param("@UrunId", ThemeHelper.SafeInt(r["UrunId"])),
                                DbHelper.Param("@Adet", ThemeHelper.SafeInt(r["Adet"], 1)));
                            eklenen++;
                        }
                        catch { }
                    }
                    RefreshCartBadge();
                    MessageBox.Show($"{eklenen} kalem ürün sepetinize aktarıldı.", "Sipariş Tekrarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("İşlem başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            LoadOrders();
        }

        private string PromptIadeNedeni(string siparisNo)
        {
            using (var dlg = new Form
            {
                Text = "İade Talebi — " + siparisNo,
                Size = new Size(460, 290),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = ThemeHelper.CanvasBg,
                Font = ThemeHelper.FontBody
            })
            {
                var card = new ModernPanel { Location = new Point(16, 16), Size = new Size(412, 218), FillColor = Color.White, CornerRadius = 12 };
                dlg.Controls.Add(card);

                card.Controls.Add(new Label
                {
                    Text = $"Sipariş No: {siparisNo} — İade Nedeniniz",
                    UseMnemonic = false,
                    Font = ThemeHelper.FontHeading,
                    ForeColor = ThemeHelper.TextDark,
                    Location = new Point(16, 16),
                    AutoSize = true
                });

                var txtNeden = new TextBox
                {
                    Location = new Point(16, 48),
                    Size = new Size(378, 96),
                    Multiline = true,
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Controls.Add(txtNeden);

                var btnGonder = ThemeHelper.CreateButton("İade Talebini Gönder", ThemeHelper.Danger, ThemeHelper.DangerDark, 194, 38, 9);
                btnGonder.Location = new Point(16, 160);
                btnGonder.Click += (s, e) =>
                {
                    if (txtNeden.Text.Trim().Length < 5)
                    {
                        MessageBox.Show("Lütfen en az 5 karakterlik bir iade nedeni yazınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNeden.Focus();
                        return;
                    }
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                card.Controls.Add(btnGonder);

                var btnIptal = ThemeHelper.CreateButton("Vazgeç", ThemeHelper.Slate, ThemeHelper.SlateDark, 170, 38, 9);
                btnIptal.Location = new Point(224, 160);
                btnIptal.Click += (s, e) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };
                card.Controls.Add(btnIptal);

                return dlg.ShowDialog(this) == DialogResult.OK ? txtNeden.Text.Trim() : null;
            }
        }

        private void ShowDiagnosticView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Kombi Arıza Kodu Teşhis Yardımcısı", "Arıza kodunu girerek olası sebebi ve uyumlu yedek parçayı hemen bulun."));

            var bar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(bar); bar.BringToFront();

            var txtKod = new TextBox { Location = new Point(22, 16), Width = 280, Font = new Font("Segoe UI", 10.5F), BorderStyle = BorderStyle.FixedSingle };
            bar.Controls.Add(txtKod);
            var btnAra = ThemeHelper.CreateButton("Arıza Kodu Ara", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 140, 32, 8);
            btnAra.Location = new Point(314, 14);
            bar.Controls.Add(btnAra);

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18), BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(flow); flow.BringToFront();

            void RenderCodes()
            {
                flow.SuspendLayout();
                flow.Controls.Clear();
                foreach (var item in KombiDiagnosticService.Search(txtKod.Text))
                {
                    var card = new ModernPanel { Size = new Size(320, 195), Margin = new Padding(8), FillColor = Color.White, CornerRadius = 12 };
                    var badge = new Label { Text = item.Code, BackColor = ThemeHelper.Danger, ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(14, 14), Size = new Size(56, 28), TextAlign = ContentAlignment.MiddleCenter };
                    card.Controls.Add(badge);
                    card.Controls.Add(new Label { Text = item.Brands, ForeColor = ThemeHelper.Primary, Font = ThemeHelper.FontSmall, Location = new Point(78, 19), Size = new Size(226, 20) });
                    card.Controls.Add(new Label { Text = item.Title, ForeColor = ThemeHelper.TextDark, Font = ThemeHelper.FontBold, Location = new Point(14, 50), Size = new Size(292, 24) });
                    card.Controls.Add(new Label { Text = item.Description, ForeColor = ThemeHelper.TextMuted, Font = ThemeHelper.FontSmall, Location = new Point(14, 76), Size = new Size(292, 62) });

                    var btnParca = ThemeHelper.CreateButton("Parçayı Bul: " + item.SuggestedPart, ThemeHelper.Primary, ThemeHelper.PrimaryDark, 292, 34, 8);
                    btnParca.Location = new Point(14, 146);
                    btnParca.Click += (s, e) =>
                    {
                        _filterArama = item.SearchTerm;
                        _filterKatId = null;
                        _filterMarkaId = null;
                        SetActiveNav(_navButtons[0]);
                        ShowProductsView();
                    };
                    card.Controls.Add(btnParca);
                    flow.Controls.Add(card);
                }
                flow.ResumeLayout();
            }

            btnAra.Click += (s, e) => RenderCodes();
            txtKod.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RenderCodes(); };
            RenderCodes();
        }

        private void ShowCatalogView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Dijital PDF Yedek Parça Kataloğu", "Güncel DNMK Kombi & Klima ürün kataloğunu açabilir veya bilgisayarınıza kaydedebilirsiniz."));

            string pdfPath = ImageHelper.GetCatalogPdfPath();
            bool exists = File.Exists(pdfPath);

            var card = new ModernPanel { Location = new Point(28, 96), Size = new Size(640, 260), FillColor = Color.White, CornerRadius = 16 };
            _contentHost.Controls.Add(card);

            card.Controls.Add(new Label { Text = "DNMK Kombi & Klima Yedek Parça Kataloğu (PDF)", UseMnemonic = false, Font = ThemeHelper.FontDisplay, ForeColor = ThemeHelper.TextDark, Location = new Point(26, 26), AutoSize = true });
            card.Controls.Add(new Label
            {
                Text = exists
                    ? $"Durum: Katalog Hazır  •  Dosya Boyutu: {Math.Round(new FileInfo(pdfPath).Length / (1024.0 * 1024.0), 2)} MB"
                    : "Katalog dosyası henüz yüklenmemiştir.",
                UseMnemonic = false,
                ForeColor = exists ? ThemeHelper.SuccessDark : ThemeHelper.Danger,
                Font = ThemeHelper.FontHeading,
                Location = new Point(28, 74),
                AutoSize = true
            });

            var btnAc = ThemeHelper.CreateButton("PDF Kataloğu Aç", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 210, 44, 10);
            btnAc.Location = new Point(28, 140);
            btnAc.Enabled = exists;
            btnAc.Click += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show("PDF açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            card.Controls.Add(btnAc);

            var btnKaydet = ThemeHelper.CreateButton("Bilgisayara İndir", ThemeHelper.Success, ThemeHelper.SuccessDark, 210, 44, 10);
            btnKaydet.Location = new Point(254, 140);
            btnKaydet.Enabled = exists;
            btnKaydet.Click += (s, e) =>
            {
                using (var sfd = new SaveFileDialog { Filter = "PDF Dosyası|*.pdf", FileName = "DNMK-Yedek-Parca-Katalog.pdf" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            File.Copy(pdfPath, sfd.FileName, true);
                            MessageBox.Show("Katalog kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex) { MessageBox.Show("Katalog kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
            };
            card.Controls.Add(btnKaydet);
        }

        private void ShowFeedbackView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Öneri, Şikayet & Yedek Parça Talebi", "Talep veya önerilerinizi doğrudan yönetim ekibimize iletin."));

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) };
            _contentHost.Controls.Add(container); container.BringToFront();

            var formCard = new ModernPanel { Dock = DockStyle.Left, Width = 380, FillColor = Color.White, CornerRadius = 14 };
            container.Controls.Add(formCard);

            int y = 18;
            formCard.Controls.Add(ThemeHelper.CreateLabel("Bildirim Türü", 18, y));
            var cmbTur = new ComboBox { Location = new Point(18, y + 20), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Yedek Parça Talebi", "Fiyat / İskonto Talebi", "Öneri", "Şikayet", "Diğer" });
            cmbTur.SelectedIndex = 0;
            formCard.Controls.Add(cmbTur); y += 54;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Konu Başlığı *", 18, y));
            var txtBaslik = new TextBox { Location = new Point(18, y + 20), Width = 340, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(txtBaslik); y += 54;

            formCard.Controls.Add(ThemeHelper.CreateLabel("Mesajınız *", 18, y));
            var txtMesaj = new TextBox { Location = new Point(18, y + 20), Size = new Size(340, 150), Multiline = true, BorderStyle = BorderStyle.FixedSingle };
            formCard.Controls.Add(txtMesaj); y += 184;

            var btnGonder = ThemeHelper.CreateButton("Bildirimi Gönder", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 340, 42, 10);
            btnGonder.Location = new Point(18, y);
            formCard.Controls.Add(btnGonder);

            var dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgv);
            var rightWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 0, 0) };
            rightWrap.Controls.Add(dgv);
            container.Controls.Add(rightWrap); rightWrap.BringToFront();

            void LoadMyFeedbacks()
            {
                dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_OneriSikayet_Listele", DbHelper.Param("@MusteriId", _user.Id));
            }

            btnGonder.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) || txtMesaj.Text.Trim().Length < 5)
                {
                    MessageBox.Show("Lütfen konu ve en az 5 karakterlik mesaj alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_OneriSikayet_Ekle",
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@AdSoyad", _user.AdSoyad),
                        DbHelper.Param("@FirmaAdi", _user.FirmaAdi),
                        DbHelper.Param("@Eposta", _user.Eposta),
                        DbHelper.Param("@Telefon", _user.Telefon),
                        DbHelper.Param("@Tur", cmbTur.SelectedItem?.ToString() ?? "Öneri"),
                        DbHelper.Param("@Baslik", txtBaslik.Text.Trim()),
                        DbHelper.Param("@Mesaj", txtMesaj.Text.Trim()));
                    txtBaslik.Clear(); txtMesaj.Clear();
                    LoadMyFeedbacks();
                    MessageBox.Show("Bildiriminiz başarıyla iletildi.", "Teşekkürler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Bildirim gönderilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            LoadMyFeedbacks();
        }

        private void ShowProfileView()
        {
            ClearContent();
            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Hesap Ayarları & Profil Yönetimi", "Kurumsal bilgilerinizi güncelleyin, şifrenizi değiştirin veya hesap durumunuzu yönetin."));

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = ThemeHelper.CanvasBg };
            _contentHost.Controls.Add(scroll); scroll.BringToFront();

            var profCard = new ModernPanel { Location = new Point(24, 20), Size = new Size(460, 470), FillColor = Color.White, CornerRadius = 14 };
            scroll.Controls.Add(profCard);

            int y = 20;
            profCard.Controls.Add(new Label { Text = "Firma ve İletişim Bilgileri", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(20, y), AutoSize = true });
            y += 36;
            var txtAd = AddProfField(profCard, "Yetkili Ad Soyad *", ref y, _user.AdSoyad);
            var txtFirma = AddProfField(profCard, "Firma Unvanı", ref y, _user.FirmaAdi);
            var txtVd = AddProfField(profCard, "Vergi Dairesi", ref y, _user.VergiDairesi);
            var txtVn = AddProfField(profCard, "Vergi No", ref y, _user.VergiNo);
            var txtTel = AddProfField(profCard, "Telefon", ref y, _user.Telefon);
            var txtAdres = AddProfField(profCard, "Adres", ref y, _user.Adres);

            var btnKaydet = ThemeHelper.CreateButton("Profil Bilgilerini Güncelle", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 416, 40, 10);
            btnKaydet.Location = new Point(20, y + 8);
            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    MessageBox.Show("Yetkili Ad Soyad alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Kullanici_ProfilGuncelle",
                        DbHelper.Param("@Id", _user.Id),
                        DbHelper.Param("@AdSoyad", txtAd.Text.Trim()),
                        DbHelper.Param("@FirmaAdi", txtFirma.Text.Trim()),
                        DbHelper.Param("@VergiDairesi", txtVd.Text.Trim()),
                        DbHelper.Param("@VergiNo", txtVn.Text.Trim()),
                        DbHelper.Param("@Telefon", txtTel.Text.Trim()),
                        DbHelper.Param("@Adres", txtAdres.Text.Trim()));
                    _user.AdSoyad = txtAd.Text.Trim();
                    _user.FirmaAdi = txtFirma.Text.Trim();
                    _user.VergiDairesi = txtVd.Text.Trim();
                    _user.VergiNo = txtVn.Text.Trim();
                    _user.Telefon = txtTel.Text.Trim();
                    _user.Adres = txtAdres.Text.Trim();
                    if (_lblUserName != null) _lblUserName.Text = _user.AdSoyad;
                    if (_lblUserFirm != null) _lblUserFirm.Text = string.IsNullOrWhiteSpace(_user.FirmaAdi) ? _user.Eposta : _user.FirmaAdi;
                    MessageBox.Show("Profil bilgileriniz güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Profil güncellenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            profCard.Controls.Add(btnKaydet);

            var passCard = new ModernPanel { Location = new Point(506, 20), Size = new Size(396, 264), FillColor = Color.White, CornerRadius = 14 };
            scroll.Controls.Add(passCard);

            int py = 18;
            passCard.Controls.Add(new Label { Text = "Şifre Değiştir", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(20, py), AutoSize = true });
            py += 34;
            var txtYeni1 = AddProfField(passCard, "Yeni Şifre (En az 6 karakter)", ref py, "", 352, true);
            var txtYeni2 = AddProfField(passCard, "Yeni Şifre (Tekrar)", ref py, "", 352, true);

            var btnSifre = ThemeHelper.CreateButton("Şifreyi Güncelle", ThemeHelper.Success, ThemeHelper.SuccessDark, 352, 40, 10);
            btnSifre.Location = new Point(20, py + 8);
            btnSifre.Click += (s, e) =>
            {
                if (txtYeni1.Text.Length < 6 || txtYeni1.Text != txtYeni2.Text)
                {
                    MessageBox.Show("Yeni şifre en az 6 karakter olmalı ve tekrarıyla eşleşmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Kullanici_SifreGuncelle",
                        DbHelper.Param("@Id", _user.Id),
                        DbHelper.Param("@Sifre", PasswordHasher.HashPassword(txtYeni1.Text)));
                    txtYeni1.Clear(); txtYeni2.Clear();
                    MessageBox.Show("Şifreniz güvenle güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Şifre güncellenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            passCard.Controls.Add(btnSifre);

            var accountCard = new ModernPanel { Location = new Point(506, 300), Size = new Size(396, 190), FillColor = Color.White, CornerRadius = 14 };
            scroll.Controls.Add(accountCard);

            accountCard.Controls.Add(new Label { Text = "Hesap Durumu & Güvenlik", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(20, 16), AutoSize = true });
            accountCard.Controls.Add(new Label
            {
                Text = $"E-Posta: {_user.Eposta}\nHesap Türü: {(_user.IsAdmin ? "Yönetici" : "Kurumsal Bayi")}   •   Genel İskonto: %{_user.IskontoOrani}",
                UseMnemonic = false,
                Font = ThemeHelper.FontSmall,
                ForeColor = ThemeHelper.TextMuted,
                Location = new Point(20, 46),
                Size = new Size(354, 38)
            });
            accountCard.Controls.Add(new Label
            {
                Text = "Hesabınızı dondurup sildiğinizde oturumunuz kapanır. İstediğiniz zaman aynı e-posta ve şifrenizle giriş yaparak hesabınızı geri getirebilirsiniz.",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8F),
                ForeColor = ThemeHelper.TextMuted,
                Location = new Point(20, 88),
                Size = new Size(354, 42)
            });

            bool isAnaAdmin = _user.Id == 1 || _user.Eposta.Equals("dinamikteknik919@gmail.com", StringComparison.OrdinalIgnoreCase);
            var btnDondur = ThemeHelper.CreateButton(isAnaAdmin ? "Ana Yönetici Hesabı Korumalı" : "Hesabımı Dondur / Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 352, 40, 10);
            btnDondur.Location = new Point(20, 134);
            btnDondur.Enabled = !isAnaAdmin;
            btnDondur.Click += (s, e) =>
            {
                string girilenSifre = PromptPasswordConfirm();
                if (girilenSifre == null) return;
                try
                {
                    var dt = DbHelper.ExecuteStoredProcedureTable("sp_Kullanici_GirisGetir", DbHelper.Param("@Eposta", _user.Eposta));
                    if (dt.Rows.Count == 0 || !PasswordHasher.VerifyPassword(girilenSifre, dt.Rows[0]["Sifre"].ToString()))
                    {
                        MessageBox.Show("Girdiğiniz şifre hatalı. İşlem iptal edildi.", "Hatalı Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    DbHelper.ExecuteStoredProcedureScalar("sp_Kullanici_HesapDondur", DbHelper.Param("@Id", _user.Id));
                    MessageBox.Show("Hesabınız başarıyla donduruldu / silindi.\n\nTekrar dönmek istediğinizde giriş ekranından aynı bilgilerle hesabınızı geri getirebilirsiniz.", "Hesap Kapatıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogoutRequested = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem tamamlanamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            accountCard.Controls.Add(btnDondur);
        }

        private string PromptPasswordConfirm()
        {
            using (var dlg = new Form
            {
                Text = "Hesap Kapatma Onayı",
                Size = new Size(420, 226),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = ThemeHelper.CanvasBg,
                Font = ThemeHelper.FontBody
            })
            {
                var card = new ModernPanel { Location = new Point(16, 16), Size = new Size(372, 156), FillColor = Color.White, CornerRadius = 12 };
                dlg.Controls.Add(card);

                card.Controls.Add(new Label
                {
                    Text = "Hesabınızı dondurmak/silmek için mevcut şifrenizi girin:",
                    UseMnemonic = false,
                    Font = ThemeHelper.FontBold,
                    ForeColor = ThemeHelper.TextDark,
                    Location = new Point(16, 16),
                    Size = new Size(340, 32)
                });

                var txtPass = new TextBox
                {
                    Location = new Point(16, 54),
                    Width = 338,
                    UseSystemPasswordChar = true,
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Controls.Add(txtPass);

                var btnOnay = ThemeHelper.CreateButton("Hesabımı Dondur / Sil", ThemeHelper.Danger, ThemeHelper.DangerDark, 174, 38, 9);
                btnOnay.Location = new Point(16, 98);
                btnOnay.Click += (s, e) =>
                {
                    if (string.IsNullOrEmpty(txtPass.Text))
                    {
                        MessageBox.Show("Lütfen şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPass.Focus();
                        return;
                    }
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                card.Controls.Add(btnOnay);

                var btnIptal = ThemeHelper.CreateButton("Vazgeç", ThemeHelper.Slate, ThemeHelper.SlateDark, 150, 38, 9);
                btnIptal.Location = new Point(204, 98);
                btnIptal.Click += (s, e) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };
                card.Controls.Add(btnIptal);

                return dlg.ShowDialog(this) == DialogResult.OK ? txtPass.Text : null;
            }
        }

        private TextBox AddProfField(Panel parent, string label, ref int y, string val, int width = 416, bool password = false)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, 20, y));
            var tb = new TextBox { Location = new Point(20, y + 19), Width = width, Text = val ?? "", UseSystemPasswordChar = password, BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(tb);
            y += 52;
            return tb;
        }
    }
}

