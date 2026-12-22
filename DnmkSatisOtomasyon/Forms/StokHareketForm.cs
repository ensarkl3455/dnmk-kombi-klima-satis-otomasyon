using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class StokHareketForm : Form
    {
        private DataGridView _dgv;
        private ComboBox _cmbKaynak;

        public StokHareketForm()
        {
            ThemeHelper.StyleForm(this, "DNMK — Stok ve İşlem Hareket Geçmişi", 1160, 660);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Stok ve İşlem Hareket Geçmişi", "Ürün, sipariş ve satış kayıtlarındaki tüm stok ve fiyat değişiklikleri."));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(body); body.BringToFront();

            var topBar = new ModernPanel { Dock = DockStyle.Top, Height = 54, FillColor = Color.White, CornerRadius = 12 };
            body.Controls.Add(topBar);
            topBar.Controls.Add(ThemeHelper.CreateLabel("İşlem Kaynağı:", 16, 17));
            _cmbKaynak = new ComboBox { Location = new Point(128, 14), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbKaynak.Items.AddRange(new object[] { "Tümü", "Urunler", "SiparisDetay", "Satislar" });
            _cmbKaynak.SelectedIndex = 0;
            _cmbKaynak.SelectedIndexChanged += (s, e) => LoadData();
            topBar.Controls.Add(_cmbKaynak);

            var btnYenile = ThemeHelper.CreateButton("Yenile", ThemeHelper.Primary, ThemeHelper.PrimaryDark, 114, 34, 8);
            btnYenile.Location = new Point(322, 10);
            btnYenile.Click += (s, e) => LoadData();
            topBar.Controls.Add(btnYenile);

            var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleGrid(_dgv);
            wrap.Controls.Add(_dgv);
            body.Controls.Add(wrap); wrap.BringToFront();
        }

        private void LoadData()
        {
            try
            {
                _dgv.DataSource = DbHelper.ExecuteStoredProcedureTable("sp_StokHareketLog_Listele",
                    DbHelper.Param("@TabloAdi", _cmbKaynak.SelectedItem?.ToString()),
                    DbHelper.Param("@Top", 200));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok hareketleri yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
