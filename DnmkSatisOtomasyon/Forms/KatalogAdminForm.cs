using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class KatalogAdminForm : Form
    {
        private Label _lblStatus;

        public KatalogAdminForm()
        {
            Text = "DNMK — PDF Katalog Yönetimi";
            Size = new Size(760, 400);
            MinimumSize = new Size(680, 360);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeHelper.CanvasBg;
            Font = ThemeHelper.FontBody;
            InitializeUi();
            RefreshInfo();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("PDF Katalog Yönetimi", "Bayilerin görüntülediği güncel PDF ürün kataloğunu yönetin."));

            var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            Controls.Add(wrap); wrap.BringToFront();

            var card = new ModernPanel { Dock = DockStyle.Fill, FillColor = Color.White, CornerRadius = 14 };
            wrap.Controls.Add(card);

            card.Controls.Add(new Label { Text = "Mevcut Dijital Ürün Kataloğu", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(24, 24), AutoSize = true });
            _lblStatus = new Label { Location = new Point(24, 58), Size = new Size(640, 44), UseMnemonic = false, Font = ThemeHelper.FontBody, ForeColor = ThemeHelper.TextMuted };
            card.Controls.Add(_lblStatus);

            var btnAc = ThemeHelper.CreateButton("Mevcut PDF'i Aç", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 190, 42, 10);
            btnAc.Location = new Point(24, 130);
            btnAc.Click += (s, e) =>
            {
                try
                {
                    string p = ImageHelper.GetCatalogPdfPath();
                    if (File.Exists(p)) Process.Start(new ProcessStartInfo(p) { UseShellExecute = true });
                    else MessageBox.Show("Katalog dosyası bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex) { MessageBox.Show("PDF açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            card.Controls.Add(btnAc);

            var btnYukle = ThemeHelper.CreateButton("Yeni PDF Katalog Yükle", ThemeHelper.Success, ThemeHelper.SuccessDark, 215, 42, 10);
            btnYukle.Location = new Point(230, 130);
            btnYukle.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog { Filter = "PDF Dosyası|*.pdf" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            string dest = Path.Combine(ImageHelper.AssetsRoot, "uploads", "katalog.pdf");
                            Directory.CreateDirectory(Path.GetDirectoryName(dest));
                            File.Copy(ofd.FileName, dest, true);
                            RefreshInfo();
                            MessageBox.Show("Yeni PDF katalog başarıyla yüklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex) { MessageBox.Show("PDF yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
            };
            card.Controls.Add(btnYukle);
        }

        private void RefreshInfo()
        {
            string p = ImageHelper.GetCatalogPdfPath();
            if (File.Exists(p))
            {
                var fi = new FileInfo(p);
                _lblStatus.Text = $"Aktif Dosya: {fi.Name}  •  Boyut: {Math.Round(fi.Length / (1024.0 * 1024.0), 2)} MB  •  Güncelleme: {fi.LastWriteTime:dd.MM.yyyy HH:mm}";
                _lblStatus.ForeColor = ThemeHelper.SuccessDark;
            }
            else
            {
                _lblStatus.Text = "Henüz bir PDF katalog yüklenmemiştir.";
                _lblStatus.ForeColor = ThemeHelper.Danger;
            }
        }
    }
}
