using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Models;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class GirisForm : Form
    {
        public SessionUser LoggedInUser { get; private set; }
        public bool OpenAdminMode { get; private set; }

        private ModernButton _btnModeMusteri;
        private ModernButton _btnModeAdmin;
        private ModernButton _btnGiris;
        private TextBox _txtEposta;
        private TextBox _txtSifre;
        private CheckBox _chkSifreGoster;
        private Label _lblMesaj;
        private Label _lblModeHint;
        private bool _isAdminSelected;

        public GirisForm()
        {
            Text = "DNMK Kombi & Klima — Kurumsal Giriş";
            Size = new Size(990, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeHelper.CanvasBg;
            Font = ThemeHelper.FontBody;
            InitializeUi();
            SetMode(false);
        }

        private void InitializeUi()
        {
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 430
            };
            leftPanel.Paint += (s, e) =>
            {
                using (var br = new LinearGradientBrush(leftPanel.ClientRectangle,
                    Color.FromArgb(11, 35, 65), Color.FromArgb(3, 105, 161), 135F))
                {
                    e.Graphics.FillRectangle(br, leftPanel.ClientRectangle);
                }
            };
            Controls.Add(leftPanel);

            leftPanel.Controls.Add(new PictureBox
            {
                Image = ImageHelper.LoadLogo(true),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(45, 72),
                Size = new Size(340, 110),
                BackColor = Color.Transparent
            });

            leftPanel.Controls.Add(new Label
            {
                Text = "Kombi & Klima Yedek Parça\nKurumsal Satış Portalı",
                UseMnemonic = false,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                Location = new Point(45, 208),
                Size = new Size(350, 75),
                BackColor = Color.Transparent
            });

            leftPanel.Controls.Add(new Label
            {
                Text = "•  54 Kategori ve 46 Lider Kombi & Klima Markası\n•  Bayiye Özel İskonto ve Canlı Döviz Kurları\n•  Anlık Stok Takibi ve Hızlı Sipariş Yönetimi\n•  Kombi Arıza Kodu Teşhis ve PDF Katalog",
                UseMnemonic = false,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 10F),
                Location = new Point(45, 300),
                Size = new Size(350, 130),
                BackColor = Color.Transparent
            });

            leftPanel.Controls.Add(new Label
            {
                Text = "DNMK Kombi & Klima Teknik Ltd. Şti.\nAkevler Mah. Pazaryolu Cad. Esenyurt / İstanbul\n0534 679 13 34 • dinamikteknik919@gmail.com",
                UseMnemonic = false,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(45, 510),
                Size = new Size(350, 65),
                BackColor = Color.Transparent
            });

            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.CanvasBg
            };
            Controls.Add(rightPanel);
            rightPanel.BringToFront();

            var card = new ModernPanel
            {
                Location = new Point(48, 32),
                Size = new Size(448, 538),
                FillColor = Color.White,
                CornerRadius = 18
            };
            rightPanel.Controls.Add(card);

            card.Controls.Add(new Label
            {
                Text = "Hoş Geldiniz",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = ThemeHelper.TextDark,
                Location = new Point(34, 24),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = "Giriş türünüzü seçin ve hesap bilgilerinizi girin.",
                UseMnemonic = false,
                Font = ThemeHelper.FontSmall,
                ForeColor = ThemeHelper.TextMuted,
                Location = new Point(36, 60),
                AutoSize = true
            });

            var toggleBg = new ModernPanel
            {
                Location = new Point(34, 90),
                Size = new Size(380, 48),
                FillColor = Color.FromArgb(241, 245, 249),
                BorderColor = ThemeHelper.BorderLight,
                CornerRadius = 12
            };
            card.Controls.Add(toggleBg);

            _btnModeMusteri = ThemeHelper.CreateButton("Müşteri / Bayi Girişi", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 182, 38, 9);
            _btnModeMusteri.Location = new Point(5, 5);
            _btnModeMusteri.Click += (s, e) => SetMode(false);
            toggleBg.Controls.Add(_btnModeMusteri);

            _btnModeAdmin = ThemeHelper.CreateButton("Yönetici (Admin)", Color.Transparent, ThemeHelper.BorderLight, 182, 38, 9);
            _btnModeAdmin.Location = new Point(193, 5);
            _btnModeAdmin.Click += (s, e) => SetMode(true);
            toggleBg.Controls.Add(_btnModeAdmin);

            _lblModeHint = new Label
            {
                Location = new Point(36, 146),
                Size = new Size(376, 22),
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeHelper.Primary
            };
            card.Controls.Add(_lblModeHint);

            card.Controls.Add(ThemeHelper.CreateLabel("Kurumsal E-Posta Adresi", 36, 178));
            _txtEposta = new TextBox
            {
                Location = new Point(36, 202),
                Size = new Size(376, 30),
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(_txtEposta);

            card.Controls.Add(ThemeHelper.CreateLabel("Şifre", 36, 246));
            _txtSifre = new TextBox
            {
                Location = new Point(36, 270),
                Size = new Size(376, 30),
                Font = new Font("Segoe UI", 10.5F),
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtSifre.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
            card.Controls.Add(_txtSifre);

            _chkSifreGoster = new CheckBox
            {
                Text = "Şifreyi Göster",
                Location = new Point(36, 308),
                AutoSize = true,
                ForeColor = ThemeHelper.TextMuted,
                Font = ThemeHelper.FontSmall
            };
            _chkSifreGoster.CheckedChanged += (s, e) => _txtSifre.UseSystemPasswordChar = !_chkSifreGoster.Checked;
            card.Controls.Add(_chkSifreGoster);

            _lblMesaj = new Label
            {
                Location = new Point(36, 336),
                Size = new Size(376, 36),
                UseMnemonic = false,
                ForeColor = ThemeHelper.Danger,
                Font = new Font("Segoe UI Semibold", 8.5F)
            };
            card.Controls.Add(_lblMesaj);

            _btnGiris = ThemeHelper.CreateButton("Giriş Yap", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 376, 44, 10);
            _btnGiris.Location = new Point(36, 376);
            _btnGiris.Font = new Font("Segoe UI Semibold", 11F);
            _btnGiris.Click += (s, e) => DoLogin();
            card.Controls.Add(_btnGiris);

            var btnKayit = ThemeHelper.CreateButton("Yeni Kurumsal Bayi Başvurusu (Kayıt Ol)", Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), 376, 38, 10);
            btnKayit.ForeColor = ThemeHelper.TextDark;
            btnKayit.Location = new Point(36, 428);
            btnKayit.Click += (s, e) =>
            {
                using (var reg = new KayitForm())
                {
                    if (reg.ShowDialog(this) == DialogResult.OK)
                    {
                        _lblMesaj.ForeColor = ThemeHelper.SuccessDark;
                        _lblMesaj.Text = "Bayi başvurunuz alındı! Yönetici onayından sonra giriş yapabilirsiniz.";
                    }
                }
            };
            card.Controls.Add(btnKayit);

            var btnDemo = ThemeHelper.CreateButton("Hızlı Test Bilgilerini Doldur", Color.FromArgb(224, 242, 254), Color.FromArgb(186, 230, 253), 376, 36, 9);
            btnDemo.ForeColor = ThemeHelper.PrimaryDark;
            btnDemo.Location = new Point(36, 476);
            btnDemo.Click += (s, e) => FillQuickCredentials();
            card.Controls.Add(btnDemo);
        }

        private void SetMode(bool adminMode)
        {
            _isAdminSelected = adminMode;
            _txtEposta.Clear();
            _txtSifre.Clear();
            _lblMesaj.Text = string.Empty;

            if (adminMode)
            {
                _btnModeAdmin.BaseColor = ThemeHelper.SidebarBg;
                _btnModeAdmin.HoverColor = ThemeHelper.SidebarHover;
                _btnModeAdmin.ForeColor = Color.White;

                _btnModeMusteri.BaseColor = Color.Transparent;
                _btnModeMusteri.HoverColor = Color.FromArgb(226, 232, 240);
                _btnModeMusteri.ForeColor = ThemeHelper.TextMuted;

                _lblModeHint.Text = "Yönetim Merkezi: Ürün, stok, sipariş, bayi onayları ve raporlar";
            }
            else
            {
                _btnModeMusteri.BaseColor = ThemeHelper.Primary;
                _btnModeMusteri.HoverColor = ThemeHelper.PrimaryDark;
                _btnModeMusteri.ForeColor = Color.White;

                _btnModeAdmin.BaseColor = Color.Transparent;
                _btnModeAdmin.HoverColor = Color.FromArgb(226, 232, 240);
                _btnModeAdmin.ForeColor = ThemeHelper.TextMuted;

                _lblModeHint.Text = "Bayi Mağazası: Yedek parça kataloğu, sepet, sipariş ve teşhis";
            }

            _btnModeAdmin.Invalidate();
            _btnModeMusteri.Invalidate();
            _txtEposta.Focus();
        }

        private void FillQuickCredentials()
        {
            if (_isAdminSelected)
            {
                _txtEposta.Text = "dinamikteknik919@gmail.com";
                _txtSifre.Text = "Admin123!";
                _lblMesaj.ForeColor = ThemeHelper.SuccessDark;
                _lblMesaj.Text = "Yönetici test bilgileri dolduruldu. Giriş Yap butonuna basabilirsiniz.";
            }
            else
            {
                _txtEposta.Text = "musteri@yeticaret.com";
                _txtSifre.Text = "Musteri123!";
                _lblMesaj.ForeColor = ThemeHelper.SuccessDark;
                _lblMesaj.Text = "Müşteri test bilgileri dolduruldu. Giriş Yap butonuna basabilirsiniz.";
            }
            _btnGiris.Focus();
        }

        private void DoLogin()
        {
            _lblMesaj.ForeColor = ThemeHelper.Danger;
            string email = _txtEposta.Text.Trim();
            string pass = _txtSifre.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                _lblMesaj.Text = "Lütfen e-posta adresinizi ve şifrenizi giriniz.";
                return;
            }

            try
            {
                DataTable dt = DbHelper.ExecuteStoredProcedureTable("sp_Kullanici_GirisGetir", DbHelper.Param("@Eposta", email));
                if (dt.Rows.Count == 0)
                {
                    LogAttempt(null, email, "Bilinmeyen", false, "Kayıtlı hesap bulunamadı");
                    _lblMesaj.Text = "E-posta adresi veya şifre hatalı.";
                    return;
                }

                DataRow row = dt.Rows[0];
                int userId = Convert.ToInt32(row["Id"]);
                string adSoyad = row["AdSoyad"].ToString();
                string dbPass = row["Sifre"].ToString();
                string rol = row["Rol"].ToString();
                bool onaylandi = row["Onaylandi"] != DBNull.Value && Convert.ToBoolean(row["Onaylandi"]);
                bool durum = row["Durum"] != DBNull.Value && Convert.ToBoolean(row["Durum"]);

                if (!PasswordHasher.VerifyPassword(pass, dbPass))
                {
                    LogAttempt(userId, email, adSoyad, false, "Hatalı şifre");
                    _lblMesaj.Text = "E-posta adresi veya şifre hatalı.";
                    return;
                }

                if (!durum)
                {
                    if (MessageBox.Show("Bu hesap daha önce dondurulmuş / silinmiş durumdadır.\n\nHesabınızı şimdi geri yükleyip tekrar aktif etmek ister misiniz?", "Hesabı Geri Getir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DbHelper.ExecuteStoredProcedureScalar("sp_Kullanici_HesapGeriGetir", DbHelper.Param("@Id", userId));
                        durum = true;
                        MessageBox.Show("Hesabınız başarıyla geri getirildi ve tekrar aktif edildi!", "Hoş Geldiniz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        LogAttempt(userId, email, adSoyad, false, "Pasif hesap");
                        _lblMesaj.Text = "Bu hesap pasif durumdadır. Giriş yapmak için hesabınızı geri getirebilirsiniz.";
                        return;
                    }
                }

                bool isAdmin = rol.Equals("Admin", StringComparison.OrdinalIgnoreCase);

                if (_isAdminSelected && !isAdmin)
                {
                    LogAttempt(userId, email, adSoyad, false, "Yetkisiz yönetici giriş denemesi");
                    _lblMesaj.Text = "Bu hesap yönetici yetkisine sahip değildir. Müşteri girişini seçiniz.";
                    return;
                }

                if (!isAdmin && !onaylandi)
                {
                    LogAttempt(userId, email, adSoyad, false, "Onay bekleyen bayi hesabı");
                    _lblMesaj.Text = "Bayilik başvurunuz henüz yönetici tarafından onaylanmamıştır.";
                    return;
                }

                if (PasswordHasher.NeedsUpgrade(dbPass))
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Kullanici_SifreGuncelle",
                        DbHelper.Param("@Id", userId),
                        DbHelper.Param("@Sifre", PasswordHasher.HashPassword(pass)));
                }

                LogAttempt(userId, email, adSoyad, true, null);

                LoggedInUser = new SessionUser
                {
                    Id = userId,
                    AdSoyad = adSoyad,
                    Eposta = row["Eposta"].ToString(),
                    Rol = rol,
                    Telefon = row["Telefon"] != DBNull.Value ? row["Telefon"].ToString() : "",
                    Adres = row["Adres"] != DBNull.Value ? row["Adres"].ToString() : "",
                    FirmaAdi = row["FirmaAdi"] != DBNull.Value ? row["FirmaAdi"].ToString() : "",
                    VergiDairesi = row["VergiDairesi"] != DBNull.Value ? row["VergiDairesi"].ToString() : "",
                    VergiNo = row["VergiNo"] != DBNull.Value ? row["VergiNo"].ToString() : "",
                    FirmaTuru = row["FirmaTuru"] != DBNull.Value ? row["FirmaTuru"].ToString() : "",
                    IskontoOrani = row["IskontoOrani"] != DBNull.Value ? Convert.ToInt32(row["IskontoOrani"]) : 0,
                    Onaylandi = onaylandi
                };

                OpenAdminMode = _isAdminSelected && isAdmin;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblMesaj.Text = "Bağlantı hatası: " + ex.Message;
            }
        }

        private void LogAttempt(int? userId, string email, string adSoyad, bool success, string err)
        {
            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_GirisLog_Ekle",
                    DbHelper.Param("@MusteriId", userId.HasValue ? (object)userId.Value : DBNull.Value),
                    DbHelper.Param("@Eposta", email),
                    DbHelper.Param("@AdSoyad", adSoyad),
                    DbHelper.Param("@Basarili", success),
                    DbHelper.Param("@HataMesaji", string.IsNullOrEmpty(err) ? (object)DBNull.Value : err));
            }
            catch
            {
            }
        }
    }
}
