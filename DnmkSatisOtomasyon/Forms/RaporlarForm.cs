using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class RaporlarForm : Form
    {
        private DataGridView _dgv;
        private Label _lblBaslik;
        private Label _lblOzet;
        private readonly List<ModernButton> _reportBtns = new List<ModernButton>();
        private Action _firstReportAction;

        public RaporlarForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Raporlar ve Satış Analizleri", 1240, 720);
            InitializeUi();
            _firstReportAction?.Invoke();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Raporlar ve Satış Analizleri", "Ürün fiyatları, en çok alışveriş yapan müşteriler, stok değerleri ve ciro istatistikleri."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var leftCard = new ModernPanel { Dock = DockStyle.Left, Width = 330, FillColor = Color.White, CornerRadius = 14, AutoScroll = true };
            body.Controls.Add(leftCard);

            int y = 12;
            AddReportBtn(leftCard, ref y, "En Pahalı & En Ucuz Ürünler", "sp_Rapor_EnPahaliVeEnUcuzUrunler", "Katalogdaki en yüksek ve en düşük fiyatlı aktif yedek parçalar");
            AddReportBtn(leftCard, ref y, "En Çok Alışveriş Yapan Müşteriler", "sp_Rapor_EnCokUrunSatinAlanMusteriler", "Sipariş adedi ve toplam harcama tutarına göre lider bayiler");
            AddReportBtn(leftCard, ref y, "Kategori Bazlı Stok & Fiyat Analizi", "sp_Rapor_KategoriBazliAnaliz", "Kategori başına ürün sayısı, ortalama fiyat ve toplam stok değeri");
            AddReportBtn(leftCard, ref y, "Marka Bazlı Dağılım Analizi", "sp_Rapor_MarkaBazliAnaliz", "Markalara göre ürün çeşitliliği, stok ve fiyat ortalamaları");
            AddReportBtn(leftCard, ref y, "En Çok Satan Ürünler", "sp_Rapor_EnCokSatanUrunler", "En yüksek satış adedine ulaşan popüler yedek parçalar");
            AddReportBtn(leftCard, ref y, "Kritik Stok Uyarı Listesi", "sp_Rapor_KritikStokUrunler", "Stok miktarı 10 ve altına düşen acil tedarik gerektiren ürünler");
            AddReportBtn(leftCard, ref y, "Tedarikçi Bazlı Stok Değeri", "sp_Rapor_TedarikciBazliAnaliz", "Tedarikçilerin sağladığı ürün sayısı ve toplam envanter değeri");
            AddReportBtn(leftCard, ref y, "Henüz Sipariş Vermeyen Bayiler", "sp_Rapor_HicSiparisVermemisMusteriler", "Kayıtlı olup henüz sipariş oluşturmamış kurumsal müşteriler");
            AddReportBtn(leftCard, ref y, "Aylık Satış ve Ciro Özeti", "sp_Rapor_AylikSatisOzeti", "Dönem bazında brüt ciro, indirim ve net satış toplamları");
            AddReportBtn(leftCard, ref y, "Ödeme Yöntemi Dağılımı", "sp_Rapor_OdemeYontemiDagilimi", "Sanal POS ve Havale/EFT bazında işlem sayısı ve ortalama sepet");

            var rightWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 0, 0, 0) };
            body.Controls.Add(rightWrap); rightWrap.BringToFront();

            var infoCard = new ModernPanel { Dock = DockStyle.Top, Height = 68, FillColor = Color.White, CornerRadius = 12, Padding = new Padding(16, 10, 14, 10) };
            _lblBaslik = new Label { Location = new Point(16, 10), AutoSize = true, UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark };
            _lblOzet = new Label { Location = new Point(16, 37), AutoSize = true, UseMnemonic = false, Font = ThemeHelper.FontSmall, ForeColor = ThemeHelper.TextMuted };
            var btnCsv = ThemeHelper.CreateButton("Excel'e Aktar (.csv)", ThemeHelper.Success, ThemeHelper.SuccessDark, 166, 38, 9);
            btnCsv.Dock = DockStyle.Right;
            btnCsv.Click += BtnCsv_Click;
            infoCard.Controls.AddRange(new Control[] { _lblBaslik, _lblOzet, btnCsv });
            rightWrap.Controls.Add(infoCard);

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            gridWrap.Controls.Add(_dgv);
            rightWrap.Controls.Add(gridWrap); gridWrap.BringToFront();
        }

        private void BtnCsv_Click(object sender, EventArgs e)
        {
            var dt = _dgv.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak rapor verisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string safeTitle = string.IsNullOrWhiteSpace(_lblBaslik.Text) ? "Rapor" : _lblBaslik.Text;
            foreach (char ch in Path.GetInvalidFileNameChars()) safeTitle = safeTitle.Replace(ch, '_');

            using (var sfd = new SaveFileDialog
            {
                Filter = "Excel CSV Dosyası (*.csv)|*.csv",
                FileName = $"DNMK_{safeTitle}_{DateTime.Now:yyyyMMdd}.csv"
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(';');
                        sb.Append(EscapeCsv(dt.Columns[c].ColumnName));
                    }
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int c = 0; c < dt.Columns.Count; c++)
                        {
                            if (c > 0) sb.Append(';');
                            string val = row[c] != DBNull.Value ? row[c].ToString() : "";
                            sb.Append(EscapeCsv(val));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Rapor Excel (.csv) formatında kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rapor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        private void AddReportBtn(Panel parent, ref int y, string title, string spName, string desc)
        {
            var btn = ThemeHelper.CreateButton(title, Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), 296, 46, 9);
            btn.ForeColor = ThemeHelper.TextDark;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Location = new Point(14, y);
            Action loadAction = () =>
            {
                foreach (var b in _reportBtns)
                {
                    bool sel = b == btn;
                    b.BaseColor = sel ? ThemeHelper.Primary : Color.FromArgb(241, 245, 249);
                    b.HoverColor = sel ? ThemeHelper.PrimaryDark : Color.FromArgb(226, 232, 240);
                    b.ForeColor = sel ? Color.White : ThemeHelper.TextDark;
                    b.Invalidate();
                }
                _lblBaslik.Text = title;
                try
                {
                    var dt = DbHelper.ExecuteStoredProcedureTable(spName);
                    _lblOzet.Text = $"{desc}  •  Listelenen Kayıt: {dt.Rows.Count}";
                    _dgv.DataSource = dt;
                }
                catch (Exception ex)
                {
                    _lblOzet.Text = "Rapor yüklenirken hata oluştu.";
                    MessageBox.Show("Rapor yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            btn.Click += (s, e) => loadAction();
            if (_firstReportAction == null) _firstReportAction = loadAction;
            parent.Controls.Add(btn);
            _reportBtns.Add(btn);
            y += 52;
        }
    }
}
