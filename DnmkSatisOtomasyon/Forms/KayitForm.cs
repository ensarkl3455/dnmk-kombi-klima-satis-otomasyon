using System;
using System.Drawing;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class KayitForm : Form
    {
        private TextBox _txtFirmaAdi, _txtVergiDairesi, _txtVergiNo, _txtAdSoyad, _txtEposta, _txtTelefon, _txtAdres, _txtSifre, _txtSifreTekrar;
        private ComboBox _cmbFirmaTuru;

        public KayitForm()
        {
            Text = "DNMK — Kurumsal Bayi Başvurusu";
            Size = new Size(560, 650);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeHelper.CanvasBg;
            Font = ThemeHelper.FontBody;
            InitializeUi();
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Kurumsal Bayi Başvurusu", "Başvurunuz yönetici onayından sonra aktif edilecektir."));

            var card = new ModernPanel
            {
                Location = new Point(22, 82),
                Size = new Size(500, 515),
                FillColor = Color.White,
                CornerRadius = 14
            };
            Controls.Add(card);

            int y = 18;
            _txtFirmaAdi = AddField(card, "Firma Ticari Unvanı *", 22, ref y, 452);

            card.Controls.Add(ThemeHelper.CreateLabel("Faaliyet Türü *", 22, y));
            _cmbFirmaTuru = new ComboBox { Location = new Point(22, y + 20), Width = 452, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbFirmaTuru.Items.AddRange(new object[] { "Özel Kombi/Klima Servisi", "Yetkili Servis", "Yedek Parça Bayisi", "Mekanik Tesisat Şirketi" });
            _cmbFirmaTuru.SelectedIndex = 0;
            card.Controls.Add(_cmbFirmaTuru);
            y += 52;

            card.Controls.Add(ThemeHelper.CreateLabel("Vergi Dairesi *", 22, y));
            _txtVergiDairesi = new TextBox { Location = new Point(22, y + 20), Width = 218, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtVergiDairesi);

            card.Controls.Add(ThemeHelper.CreateLabel("Vergi No (10-11 Hane) *", 254, y));
            _txtVergiNo = new TextBox { Location = new Point(254, y + 20), Width = 220, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtVergiNo);
            y += 52;

            card.Controls.Add(ThemeHelper.CreateLabel("Yetkili Ad Soyad *", 22, y));
            _txtAdSoyad = new TextBox { Location = new Point(22, y + 20), Width = 218, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtAdSoyad);

            card.Controls.Add(ThemeHelper.CreateLabel("Telefon *", 254, y));
            _txtTelefon = new TextBox { Location = new Point(254, y + 20), Width = 220, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtTelefon);
            y += 52;

            _txtEposta = AddField(card, "Kurumsal E-Posta *", 22, ref y, 452);
            _txtAdres = AddField(card, "Firma Fatura ve Sevk Adresi *", 22, ref y, 452);

            card.Controls.Add(ThemeHelper.CreateLabel("Şifre (En az 6 karakter) *", 22, y));
            _txtSifre = new TextBox { Location = new Point(22, y + 20), Width = 218, UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtSifre);

            card.Controls.Add(ThemeHelper.CreateLabel("Şifre Tekrar *", 254, y));
            _txtSifreTekrar = new TextBox { Location = new Point(254, y + 20), Width = 220, UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(_txtSifreTekrar);
            y += 60;

            var btnKaydet = ThemeHelper.CreateButton("Başvuruyu Gönder", ThemeHelper.Success, ThemeHelper.SuccessDark, 230, 42, 10);
            btnKaydet.Location = new Point(22, y);
            btnKaydet.Click += BtnKaydet_Click;
            card.Controls.Add(btnKaydet);

            var btnIptal = ThemeHelper.CreateButton("Vazgeç", ThemeHelper.Slate, ThemeHelper.SlateDark, 206, 42, 10);
            btnIptal.Location = new Point(268, y);
            btnIptal.Click += (s, e) => Close();
            card.Controls.Add(btnIptal);
        }

        private TextBox AddField(Panel parent, string label, int x, ref int y, int width)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, x, y));
            var tb = new TextBox { Location = new Point(x, y + 20), Width = width, BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(tb);
            y += 52;
            return tb;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtFirmaAdi.Text) || string.IsNullOrWhiteSpace(_txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(_txtEposta.Text) || string.IsNullOrWhiteSpace(_txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(_txtVergiDairesi.Text) || string.IsNullOrWhiteSpace(_txtVergiNo.Text) ||
                string.IsNullOrWhiteSpace(_txtAdres.Text))
            {
                MessageBox.Show("Lütfen tüm zorunlu alanları doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_txtSifre.Text.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_txtSifre.Text != _txtSifreTekrar.Text)
            {
                MessageBox.Show("Girilen şifreler uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DbHelper.ExecuteStoredProcedureScalar("sp_Musteri_KayitOl",
                    DbHelper.Param("@AdSoyad", _txtAdSoyad.Text.Trim()),
                    DbHelper.Param("@Eposta", _txtEposta.Text.Trim()),
                    DbHelper.Param("@Sifre", PasswordHasher.HashPassword(_txtSifre.Text)),
                    DbHelper.Param("@Telefon", _txtTelefon.Text.Trim()),
                    DbHelper.Param("@Adres", _txtAdres.Text.Trim()),
                    DbHelper.Param("@FirmaAdi", _txtFirmaAdi.Text.Trim()),
                    DbHelper.Param("@VergiDairesi", _txtVergiDairesi.Text.Trim()),
                    DbHelper.Param("@VergiNo", _txtVergiNo.Text.Trim()),
                    DbHelper.Param("@FirmaTuru", _cmbFirmaTuru.SelectedItem?.ToString() ?? "Özel Kombi/Klima Servisi"),
                    DbHelper.Param("@YetkiliServisMarkalari", DBNull.Value));

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt oluşturulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

