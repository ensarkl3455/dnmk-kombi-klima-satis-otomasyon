using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Models;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class UrunDetayForm : Form
    {
        private readonly DataRow _row;
        private readonly SessionUser _user;
        private NumericUpDown _numAdet;
        public bool AddedToCart { get; private set; }

        public UrunDetayForm(DataRow productRow, SessionUser user)
        {
            _row = productRow;
            _user = user;
            Text = "Ürün Detayı — " + productRow["UrunAdi"];
            Size = new Size(820, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeHelper.CanvasBg;
            Font = ThemeHelper.FontBody;
            InitializeUi();
        }

        private void InitializeUi()
        {
            int urunId = Convert.ToInt32(_row["Id"]);
            int katId = Convert.ToInt32(_row["KategoriId"]);
            string ad = _row["UrunAdi"].ToString();
            string parcaKodu = _row["ParcaKodu"].ToString();
            string marka = _row["MarkaAdi"].ToString();
            string kategori = _row["KategoriAd"].ToString();
            string uyumluluk = _row["ModelUyumluluk"] != DBNull.Value ? _row["ModelUyumluluk"].ToString() : "Tüm Modellerle Uyumlu";
            string aciklama = _row["Aciklama"] != DBNull.Value ? _row["Aciklama"].ToString() : "";
            string foto = _row["FotografYolu"] != DBNull.Value ? _row["FotografYolu"].ToString() : "";
            string paraBirimi = _row["ParaBirimi"] != DBNull.Value ? _row["ParaBirimi"].ToString() : "TRY";
            decimal fiyat = Convert.ToDecimal(_row["Fiyat"]);
            decimal fiyatTry = LiveCurrencyService.ConvertToTry(fiyat, paraBirimi);
            int stok = Convert.ToInt32(_row["StokMiktari"]);
            int kdv = Convert.ToInt32(_row["KdvOrani"]);

            int iskontoOrani = 0;
            string iskontoTuru = "Standart";
            try
            {
                var dtIsk = DbHelper.ExecuteStoredProcedureTable("sp_Iskonto_Hesapla",
                    DbHelper.Param("@MusteriId", _user.Id),
                    DbHelper.Param("@UrunId", urunId),
                    DbHelper.Param("@KategoriId", katId));
                if (dtIsk.Rows.Count > 0)
                {
                    iskontoOrani = Convert.ToInt32(dtIsk.Rows[0]["IskontoOrani"]);
                    iskontoTuru = dtIsk.Rows[0]["IskontoTuru"].ToString();
                }
            }
            catch { }

            decimal indirimliFiyat = iskontoOrani > 0 ? Math.Round(fiyatTry * (1m - iskontoOrani / 100m), 2) : fiyatTry;

            var card = new ModernPanel
            {
                Location = new Point(20, 20),
                Size = new Size(764, 440),
                FillColor = Color.White,
                CornerRadius = 16
            };
            Controls.Add(card);

            var imgBox = new ModernPanel
            {
                Location = new Point(24, 24),
                Size = new Size(310, 310),
                FillColor = Color.FromArgb(248, 250, 252),
                CornerRadius = 12
            };
            var pic = new PictureBox
            {
                Image = ImageHelper.LoadImage(foto, ad, 290, 290),
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = Color.Transparent
            };
            imgBox.Controls.Add(pic);
            card.Controls.Add(imgBox);

            var lblStokBadge = new Label
            {
                Text = stok > 0 ? $"STOKTA MEVCUT ({stok} Adet)" : "STOK TÜKENDİ",
                BackColor = stok > 0 ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226),
                ForeColor = stok > 0 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27),
                Font = new Font("Segoe UI Semibold", 9F),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(24, 348),
                Size = new Size(310, 34)
            };
            card.Controls.Add(lblStokBadge);

            int x = 356;
            card.Controls.Add(new Label
            {
                Text = $"{marka.ToUpperInvariant()}  •  {kategori}",
                ForeColor = ThemeHelper.Primary,
                Font = new Font("Segoe UI Semibold", 9F),
                Location = new Point(x, 24),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = ad,
                ForeColor = ThemeHelper.TextDark,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(x, 48),
                Size = new Size(384, 62)
            });

            card.Controls.Add(new Label
            {
                Text = $"Parça Kodu (OEM): {parcaKodu}    |    KDV: %{kdv}",
                ForeColor = ThemeHelper.TextMuted,
                Font = ThemeHelper.FontSmall,
                Location = new Point(x, 114),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = $"Uyumlu Modeller: {uyumluluk}",
                ForeColor = ThemeHelper.TextDark,
                Font = ThemeHelper.FontBody,
                Location = new Point(x, 138),
                Size = new Size(384, 38)
            });

            var priceBox = new ModernPanel
            {
                Location = new Point(x, 184),
                Size = new Size(382, 88),
                FillColor = Color.FromArgb(240, 249, 255),
                BorderColor = Color.FromArgb(186, 230, 253),
                CornerRadius = 12
            };
            card.Controls.Add(priceBox);

            if (iskontoOrani > 0)
            {
                priceBox.Controls.Add(new Label
                {
                    Text = $"Liste Fiyatı: {fiyatTry:N2} ₺   •   %{iskontoOrani} {iskontoTuru}",
                    ForeColor = ThemeHelper.SuccessDark,
                    Font = new Font("Segoe UI Semibold", 8.5F),
                    Location = new Point(14, 12),
                    AutoSize = true
                });
            }
            else
            {
                priceBox.Controls.Add(new Label
                {
                    Text = "Kurumsal Bayi Fiyatı (KDV Dahil)",
                    ForeColor = ThemeHelper.TextMuted,
                    Font = ThemeHelper.FontSmall,
                    Location = new Point(14, 12),
                    AutoSize = true
                });
            }

            priceBox.Controls.Add(new Label
            {
                Text = $"{indirimliFiyat:N2} ₺",
                ForeColor = ThemeHelper.SidebarBg,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                Location = new Point(12, 34),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(aciklama) ? "Orijinal uyumlu yedek parça." : aciklama,
                ForeColor = ThemeHelper.TextMuted,
                Font = ThemeHelper.FontSmall,
                Location = new Point(x, 282),
                Size = new Size(382, 54)
            });

            card.Controls.Add(ThemeHelper.CreateLabel("Adet:", x, 355));
            _numAdet = new NumericUpDown
            {
                Location = new Point(x + 48, 351),
                Width = 76,
                Minimum = 1,
                Maximum = Math.Max(1, stok),
                Value = 1,
                Font = new Font("Segoe UI", 10.5F),
                Enabled = stok > 0
            };
            card.Controls.Add(_numAdet);

            var btnSepet = ThemeHelper.CreateButton("Sepete Ekle", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 244, 42, 10);
            btnSepet.Location = new Point(x + 136, 344);
            btnSepet.Enabled = stok > 0;
            btnSepet.Click += (s, e) =>
            {
                try
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Ekle",
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@UrunId", urunId),
                        DbHelper.Param("@Adet", (int)_numAdet.Value));
                    AddedToCart = true;
                    MessageBox.Show("Ürün sepetinize eklendi!", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            card.Controls.Add(btnSepet);
        }
    }
}

