using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Models;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class AdminAnaForm : Form
    {
        private readonly SessionUser _user;
        public bool LogoutRequested { get; private set; }
        public bool SwitchToStoreRequested { get; private set; }

        private Panel _contentHost;
        private readonly List<ModernButton> _navButtons = new List<ModernButton>();

        public AdminAnaForm(SessionUser user)
        {
            _user = user;
            ThemeHelper.StyleForm(this, "DNMK Kombi & Klima — Yönetim Merkezi", 1360, 820);
            InitializeShell();
            ShowDashboard();
        }

        private void InitializeShell()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 256,
                BackColor = ThemeHelper.SidebarBg
            };
            Controls.Add(sidebar);

            sidebar.Controls.Add(new PictureBox
            {
                Image = ImageHelper.LoadLogo(true),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(18, 14),
                Size = new Size(220, 58),
                BackColor = Color.Transparent
            });

            var adminBadge = new ModernPanel
            {
                Location = new Point(14, 80),
                Size = new Size(228, 54),
                FillColor = ThemeHelper.SidebarHover,
                BorderThickness = 0,
                CornerRadius = 10
            };
            adminBadge.Controls.Add(new Label { Text = _user.AdSoyad, UseMnemonic = false, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5F), Location = new Point(12, 8), Size = new Size(204, 18) });
            adminBadge.Controls.Add(new Label { Text = "Yönetici Hesabı", UseMnemonic = false, ForeColor = Color.FromArgb(56, 189, 248), Font = new Font("Segoe UI", 8F), Location = new Point(12, 29), Size = new Size(204, 16) });
            sidebar.Controls.Add(adminBadge);

            var navScroll = new Panel
            {
                Location = new Point(0, 142),
                Size = new Size(256, Height - 286),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                AutoScroll = true,
                BackColor = ThemeHelper.SidebarBg
            };
            sidebar.Controls.Add(navScroll);

            int y = 4;
            var btnDash = AddNav(navScroll, "Gösterge Paneli", ref y, ShowDashboard);
            AddNav(navScroll, "Ürün Yönetimi", ref y, () => OpenModal(new UrunlerForm()));
            AddNav(navScroll, "Kategori Yönetimi", ref y, () => OpenModal(new KategorilerForm()));
            AddNav(navScroll, "Marka Yönetimi", ref y, () => OpenModal(new MarkalarForm()));
            AddNav(navScroll, "Tedarikçi Yönetimi", ref y, () => OpenModal(new TedarikcilerForm()));
            AddNav(navScroll, "Müşteri & Bayi Yönetimi", ref y, () => OpenModal(new MusterilerForm()));
            AddNav(navScroll, "İskonto Yönetimi", ref y, () => OpenModal(new IskontoForm()));
            AddNav(navScroll, "Sipariş Yönetimi", ref y, () => OpenModal(new SiparislerForm()));
            AddNav(navScroll, "Satışlar & Ödemeler", ref y, () => OpenModal(new SatislarForm()));
            AddNav(navScroll, "Öneri & Şikayetler", ref y, () => OpenModal(new OneriSikayetAdminForm()));
            AddNav(navScroll, "Stok Hareket Geçmişi", ref y, () => OpenModal(new StokHareketForm()));
            AddNav(navScroll, "Raporlar & Analizler", ref y, () => OpenModal(new RaporlarForm()));
            AddNav(navScroll, "PDF Katalog Yönetimi", ref y, () => OpenModal(new KatalogAdminForm()));

            var btnStore = ThemeHelper.CreateButton("Müşteri Mağazasını Aç", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 224, 38, 9);
            btnStore.Location = new Point(16, Height - 126);
            btnStore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnStore.Click += (s, e) => { SwitchToStoreRequested = true; Close(); };
            sidebar.Controls.Add(btnStore);

            var btnLogout = ThemeHelper.CreateButton("Çıkış Yap / Hesap Değiştir", Color.FromArgb(51, 65, 85), ThemeHelper.Danger, 224, 38, 9);
            btnLogout.Location = new Point(16, Height - 80);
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

            SetActive(btnDash);
        }

        private ModernButton AddNav(Panel container, string text, ref int y, Action action)
        {
            var btn = new ModernButton
            {
                Text = text,
                BaseColor = Color.Transparent,
                HoverColor = ThemeHelper.SidebarHover,
                ForeColor = Color.FromArgb(203, 213, 225),
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(14, y),
                Size = new Size(222, 38),
                CornerRadius = 9,
                Padding = new Padding(8, 0, 0, 0)
            };
            btn.Click += (s, e) => { SetActive(btn); action(); };
            container.Controls.Add(btn);
            _navButtons.Add(btn);
            y += 42;
            return btn;
        }

        private void SetActive(ModernButton active)
        {
            foreach (var b in _navButtons)
            {
                bool sel = b == active;
                b.BaseColor = sel ? ThemeHelper.SidebarActive : Color.Transparent;
                b.HoverColor = sel ? ThemeHelper.PrimaryDark : ThemeHelper.SidebarHover;
                b.ForeColor = sel ? Color.White : Color.FromArgb(203, 213, 225);
                b.Invalidate();
            }
        }

        private void OpenModal(Form child)
        {
            using (child)
            {
                child.ShowDialog(this);
            }
            SetActive(_navButtons[0]);
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            _contentHost.SuspendLayout();
            _contentHost.Controls.Clear();

            _contentHost.Controls.Add(ThemeHelper.CreatePageHeader("Yönetim Merkezi — Gösterge Paneli", "Mağaza performansı, bekleyen işlemler, son siparişler ve kritik stok durumu."));

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(22, 16, 22, 22),
                BackColor = ThemeHelper.CanvasBg
            };
            _contentHost.Controls.Add(scroll);
            scroll.BringToFront();

            DataRow ozet = null;
            try
            {
                var dt = DbHelper.ExecuteStoredProcedureTable("sp_Dashboard_Ozet");
                if (dt.Rows.Count > 0) ozet = dt.Rows[0];
            }
            catch { }

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scroll.Controls.Add(layout);

            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 108,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12),
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 6; i++) kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
            kpiGrid.Controls.Add(CreateKpi("Aktif Ürün", ozet?["AktifUrunSayisi"]?.ToString() ?? "0", ThemeHelper.Primary), 0, 0);
            kpiGrid.Controls.Add(CreateKpi("Kategoriler", ozet?["KategoriSayisi"]?.ToString() ?? "0", ThemeHelper.SidebarBg), 1, 0);
            kpiGrid.Controls.Add(CreateKpi("Müşteri / Bayi", ozet?["MusteriSayisi"]?.ToString() ?? "0", ThemeHelper.Purple), 2, 0);
            kpiGrid.Controls.Add(CreateKpi("Toplam Sipariş", ozet?["SiparisSayisi"]?.ToString() ?? "0", ThemeHelper.Warning), 3, 0);
            kpiGrid.Controls.Add(CreateKpi("Toplam Ciro", ozet != null ? $"{Convert.ToDecimal(ozet["ToplamCiro"]):N2} ₺" : "0 ₺", ThemeHelper.Success), 4, 0);
            kpiGrid.Controls.Add(CreateKpi("Kritik Stok", ozet?["KritikStokSayisi"]?.ToString() ?? "0", ThemeHelper.Danger), 5, 0);
            layout.Controls.Add(kpiGrid, 0, 0);

            var quickGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 14),
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 6; i++) quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
            quickGrid.Controls.Add(QuickBtn("Yeni Ürün / Ürünler", ThemeHelper.Primary, ThemeHelper.PrimaryDark, () => OpenModal(new UrunlerForm())), 0, 0);
            quickGrid.Controls.Add(QuickBtn("Sipariş & İade", ThemeHelper.Warning, ThemeHelper.WarningDark, () => OpenModal(new SiparislerForm())), 1, 0);
            quickGrid.Controls.Add(QuickBtn($"Onay Bekleyen ({ozet?["OnayBekleyenBayi"] ?? 0})", ThemeHelper.Purple, ThemeHelper.PurpleDark, () => OpenModal(new MusterilerForm())), 2, 0);
            quickGrid.Controls.Add(QuickBtn($"Bildirim / İade ({ozet?["YeniBildirimSayisi"] ?? 0})", ThemeHelper.Danger, ThemeHelper.DangerDark, () => OpenModal(new OneriSikayetAdminForm())), 3, 0);
            quickGrid.Controls.Add(QuickBtn("İskonto Yönetimi", ThemeHelper.Success, ThemeHelper.SuccessDark, () => OpenModal(new IskontoForm())), 4, 0);
            quickGrid.Controls.Add(QuickBtn("Raporlar & Analizler", ThemeHelper.SidebarBg, ThemeHelper.SidebarHover, () => OpenModal(new RaporlarForm())), 5, 0);
            layout.Controls.Add(quickGrid, 0, 1);

            var ordersCard = new ModernPanel
            {
                Dock = DockStyle.Top,
                Height = 270,
                FillColor = Color.White,
                CornerRadius = 14,
                Padding = new Padding(14, 44, 14, 14),
                Margin = new Padding(0, 0, 0, 14)
            };
            ordersCard.Controls.Add(new Label
            {
                Text = "Son Siparişler",
                UseMnemonic = false,
                Font = ThemeHelper.FontHeading,
                ForeColor = ThemeHelper.TextDark,
                Location = new Point(16, 12),
                AutoSize = true
            });
            var dgvOrders = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgvOrders);
            try
            {
                dgvOrders.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Siparis_Listele");
                if (dgvOrders.Columns.Contains("MusteriId")) dgvOrders.Columns["MusteriId"].Visible = false;
                ThemeHelper.FitColumnsReadable(dgvOrders);
            }
            catch { }
            ordersCard.Controls.Add(dgvOrders);
            layout.Controls.Add(ordersCard, 0, 2);

            var stockCard = new ModernPanel
            {
                Dock = DockStyle.Top,
                Height = 260,
                FillColor = Color.White,
                CornerRadius = 14,
                Padding = new Padding(14, 44, 14, 14),
                Margin = new Padding(0, 0, 0, 10)
            };
            stockCard.Controls.Add(new Label
            {
                Text = "Kritik Stok Seviyesindeki Ürünler (10 ve Altı)",
                UseMnemonic = false,
                Font = ThemeHelper.FontHeading,
                ForeColor = ThemeHelper.Danger,
                Location = new Point(16, 12),
                AutoSize = true
            });
            var dgvStock = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(dgvStock);
            try
            {
                dgvStock.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_Rapor_KritikStokUrunler", DbHelper.Param("@Esik", 10));
            }
            catch { }
            stockCard.Controls.Add(dgvStock);
            layout.Controls.Add(stockCard, 0, 3);

            _contentHost.ResumeLayout();
        }

        private ModernPanel CreateKpi(string label, string val, Color accent)
        {
            var card = new ModernPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 8, 0), FillColor = Color.White, CornerRadius = 14 };
            card.Controls.Add(new Panel { Location = new Point(14, 14), Size = new Size(34, 5), BackColor = accent });
            card.Controls.Add(new Label { Text = label, UseMnemonic = false, ForeColor = ThemeHelper.TextMuted, Font = ThemeHelper.FontSmall, Location = new Point(14, 26), AutoSize = true });
            card.Controls.Add(new Label { Text = val, UseMnemonic = false, ForeColor = ThemeHelper.TextDark, Font = new Font("Segoe UI", 15F, FontStyle.Bold), Location = new Point(12, 52), AutoSize = true });
            return card;
        }

        private ModernButton QuickBtn(string text, Color c1, Color c2, Action onClick)
        {
            var b = ThemeHelper.CreateButton(text, c1, c2, 180, 42, 10);
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(0, 0, 8, 0);
            b.Click += (s, e) => onClick();
            return b;
        }
    }
}
