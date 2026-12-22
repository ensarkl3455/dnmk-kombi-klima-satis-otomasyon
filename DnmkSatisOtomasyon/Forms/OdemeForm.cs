using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Data;
using DnmkSatisOtomasyon.Models;
using DnmkSatisOtomasyon.Services;
using DnmkSatisOtomasyon.UI;

namespace DnmkSatisOtomasyon.Forms
{
    public class OdemeForm : Form
    {
        private readonly SessionUser _user;
        private readonly DataTable _cartTable;
        private TextBox _txtFirma, _txtVergiD, _txtVergiNo, _txtAlici, _txtTel, _txtIl, _txtIlce, _txtAdres;
        private TextBox _txtKartSahibi, _txtKartNo, _txtAy, _txtYil, _txtCvc;
        private ComboBox _cmbFaturaTuru, _cmbOdeme;
        private Panel _pnlKart;
        private CheckBox _chkSozlesme;
        private decimal _indirimliAraToplam;
        private decimal _toplamIndirim;
        private decimal _genelToplam;
        private bool _formattingCard;
        private readonly List<(int UrunId, int Adet, decimal BirimFiyat)> _items = new List<(int, int, decimal)>();

        public bool OrderCompleted { get; private set; }
        public string CreatedOrderNo { get; private set; }

        public OdemeForm(SessionUser user, DataTable cartTable)
        {
            _user = user;
            _cartTable = cartTable;
            CalculateTotals();
            Text = "DNMK — Güvenli Sipariş ve Ödeme";
            Size = new Size(920, 660);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeHelper.CanvasBg;
            Font = ThemeHelper.FontBody;
            InitializeUi();
        }

        private void CalculateTotals()
        {
            decimal listeToplam = 0;
            _indirimliAraToplam = 0;
            _items.Clear();

            foreach (DataRow r in _cartTable.Rows)
            {
                int urunId = Convert.ToInt32(r["UrunId"]);
                int katId = Convert.ToInt32(r["KategoriId"]);
                int adet = Convert.ToInt32(r["Adet"]);
                decimal fiyat = LiveCurrencyService.ConvertToTry(Convert.ToDecimal(r["Fiyat"]), r["ParaBirimi"]?.ToString());

                int iskonto = 0;
                try
                {
                    var dtIsk = DbHelper.ExecuteStoredProcedureTable("sp_Iskonto_Hesapla",
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@UrunId", urunId),
                        DbHelper.Param("@KategoriId", katId));
                    if (dtIsk.Rows.Count > 0) iskonto = Convert.ToInt32(dtIsk.Rows[0]["IskontoOrani"]);
                }
                catch { }

                decimal birim = iskonto > 0 ? Math.Round(fiyat * (1m - iskonto / 100m), 2) : fiyat;
                listeToplam += fiyat * adet;
                _indirimliAraToplam += birim * adet;
                _items.Add((urunId, adet, birim));
            }

            _toplamIndirim = Math.Max(0, listeToplam - _indirimliAraToplam);
            _genelToplam = _indirimliAraToplam;
        }

        private void InitializeUi()
        {
            Controls.Add(ThemeHelper.CreatePageHeader("Sipariş ve Ödeme", "Fatura, teslimat ve ödeme bilgilerinizi onaylayarak siparişinizi tamamlayın."));

            var leftCard = new ModernPanel { Location = new Point(20, 84), Size = new Size(440, 520), FillColor = Color.White, CornerRadius = 14 };
            Controls.Add(leftCard);

            int y = 16;
            leftCard.Controls.Add(new Label { Text = "Kurumsal Fatura & Teslimat Bilgileri", UseMnemonic = false, Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(18, y), AutoSize = true });
            y += 32;

            _txtFirma = AddText(leftCard, "Firma Unvanı *", 18, ref y, 400, _user.FirmaAdi);
            leftCard.Controls.Add(ThemeHelper.CreateLabel("Vergi Dairesi *", 18, y));
            _txtVergiD = new TextBox { Location = new Point(18, y + 19), Width = 192, Text = _user.VergiDairesi, BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtVergiD);
            leftCard.Controls.Add(ThemeHelper.CreateLabel("Vergi No *", 222, y));
            _txtVergiNo = new TextBox { Location = new Point(222, y + 19), Width = 196, Text = _user.VergiNo, BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtVergiNo);
            y += 50;

            leftCard.Controls.Add(ThemeHelper.CreateLabel("Fatura Türü", 18, y));
            _cmbFaturaTuru = new ComboBox { Location = new Point(18, y + 19), Width = 400, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbFaturaTuru.Items.AddRange(new object[] { "Kurumsal E-Fatura", "Kurumsal E-Arşiv" });
            _cmbFaturaTuru.SelectedIndex = 0;
            leftCard.Controls.Add(_cmbFaturaTuru);
            y += 50;

            leftCard.Controls.Add(ThemeHelper.CreateLabel("Teslim Alacak Yetkili *", 18, y));
            _txtAlici = new TextBox { Location = new Point(18, y + 19), Width = 192, Text = _user.AdSoyad, BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtAlici);
            leftCard.Controls.Add(ThemeHelper.CreateLabel("Telefon *", 222, y));
            _txtTel = new TextBox { Location = new Point(222, y + 19), Width = 196, Text = _user.Telefon, BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtTel);
            y += 50;

            leftCard.Controls.Add(ThemeHelper.CreateLabel("İl *", 18, y));
            _txtIl = new TextBox { Location = new Point(18, y + 19), Width = 192, Text = "İstanbul", BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtIl);
            leftCard.Controls.Add(ThemeHelper.CreateLabel("İlçe *", 222, y));
            _txtIlce = new TextBox { Location = new Point(222, y + 19), Width = 196, Text = "Esenyurt", BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtIlce);
            y += 50;

            leftCard.Controls.Add(ThemeHelper.CreateLabel("Teslimat Adresi *", 18, y));
            _txtAdres = new TextBox { Location = new Point(18, y + 19), Size = new Size(400, 68), Multiline = true, Text = _user.Adres, BorderStyle = BorderStyle.FixedSingle };
            leftCard.Controls.Add(_txtAdres);

            var rightCard = new ModernPanel { Location = new Point(476, 84), Size = new Size(410, 520), FillColor = Color.White, CornerRadius = 14 };
            Controls.Add(rightCard);

            int ry = 16;
            rightCard.Controls.Add(new Label { Text = "Ödeme Yöntemi ve Özet", Font = ThemeHelper.FontHeading, ForeColor = ThemeHelper.TextDark, Location = new Point(18, ry), AutoSize = true });
            ry += 34;

            rightCard.Controls.Add(ThemeHelper.CreateLabel("Ödeme Seçeneği", 18, ry));
            _cmbOdeme = new ComboBox { Location = new Point(18, ry + 19), Width = 372, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOdeme.Items.AddRange(new object[] { "PayTR Sanal POS (Kredi Kartı)", "Kurumsal Havale / EFT" });
            _cmbOdeme.SelectedIndex = 0;
            _cmbOdeme.SelectedIndexChanged += (s, e) => _pnlKart.Visible = _cmbOdeme.SelectedIndex == 0;
            rightCard.Controls.Add(_cmbOdeme);
            ry += 54;

            _pnlKart = new Panel { Location = new Point(18, ry), Size = new Size(372, 184), BackColor = Color.FromArgb(248, 250, 252) };
            rightCard.Controls.Add(_pnlKart);

            int ky = 10;
            _txtKartSahibi = AddText(_pnlKart, "Kart Üzerindeki İsim", 12, ref ky, 346, _user.AdSoyad.ToUpperInvariant());
            _txtKartNo = AddText(_pnlKart, "Kart Numarası (16 Hane)", 12, ref ky, 346, "4543 6000 1234 5678");
            _txtKartNo.MaxLength = 19;
            _txtKartNo.KeyPress += TxtKartNo_KeyPress;
            _txtKartNo.TextChanged += TxtKartNo_TextChanged;
            _pnlKart.Controls.Add(ThemeHelper.CreateLabel("Ay", 12, ky));
            _txtAy = new TextBox { Location = new Point(12, ky + 19), Width = 96, Text = "12", MaxLength = 2, BorderStyle = BorderStyle.FixedSingle };
            _txtAy.KeyPress += DigitsOnly_KeyPress;
            _pnlKart.Controls.Add(_txtAy);
            _pnlKart.Controls.Add(ThemeHelper.CreateLabel("Yıl", 124, ky));
            _txtYil = new TextBox { Location = new Point(124, ky + 19), Width = 96, Text = "2029", MaxLength = 4, BorderStyle = BorderStyle.FixedSingle };
            _txtYil.KeyPress += DigitsOnly_KeyPress;
            _pnlKart.Controls.Add(_txtYil);
            _pnlKart.Controls.Add(ThemeHelper.CreateLabel("CVC", 236, ky));
            _txtCvc = new TextBox { Location = new Point(236, ky + 19), Width = 122, Text = "456", MaxLength = 4, BorderStyle = BorderStyle.FixedSingle };
            _txtCvc.KeyPress += DigitsOnly_KeyPress;
            _pnlKart.Controls.Add(_txtCvc);
            ry += 196;

            var summary = new ModernPanel { Location = new Point(18, ry), Size = new Size(372, 92), FillColor = Color.FromArgb(240, 249, 255), BorderColor = Color.FromArgb(186, 230, 253), CornerRadius = 10 };
            rightCard.Controls.Add(summary);
            summary.Controls.Add(new Label { Text = $"Ürün Adedi: {_items.Count} Kalem   |   İskonto Kazancı: {_toplamIndirim:N2} ₺", ForeColor = ThemeHelper.SuccessDark, Font = ThemeHelper.FontSmall, Location = new Point(12, 12), AutoSize = true });
            summary.Controls.Add(new Label { Text = $"Ödenecek Toplam: {_genelToplam:N2} ₺", ForeColor = ThemeHelper.SidebarBg, Font = new Font("Segoe UI", 16F, FontStyle.Bold), Location = new Point(12, 42), AutoSize = true });
            ry += 104;

            _chkSozlesme = new CheckBox { Text = "Ön Bilgilendirme ve Mesafeli Satış Sözleşmesi'ni onaylıyorum.", Location = new Point(18, ry), Size = new Size(372, 34), Checked = true, Font = ThemeHelper.FontSmall };
            rightCard.Controls.Add(_chkSozlesme);
            ry += 42;

            var btnOnayla = ThemeHelper.CreateButton("Siparişi Onayla ve Tamamla", ThemeHelper.Success, ThemeHelper.SuccessDark, 372, 44, 10);
            btnOnayla.Location = new Point(18, ry);
            btnOnayla.Font = new Font("Segoe UI Semibold", 10.5F);
            btnOnayla.Click += BtnOnayla_Click;
            rightCard.Controls.Add(btnOnayla);
        }

        private TextBox AddText(Panel parent, string label, int x, ref int y, int width, string val)
        {
            parent.Controls.Add(ThemeHelper.CreateLabel(label, x, y));
            var tb = new TextBox { Location = new Point(x, y + 19), Width = width, Text = val ?? "", BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(tb);
            y += 50;
            return tb;
        }

        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtKartNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            int digitCount = 0;
            foreach (char c in _txtKartNo.Text)
            {
                if (char.IsDigit(c)) digitCount++;
            }

            int selectedDigits = 0;
            foreach (char c in _txtKartNo.SelectedText)
            {
                if (char.IsDigit(c)) selectedDigits++;
            }

            if (digitCount - selectedDigits >= 16)
            {
                e.Handled = true;
            }
        }

        private void TxtKartNo_TextChanged(object sender, EventArgs e)
        {
            if (_formattingCard) return;
            _formattingCard = true;
            try
            {
                string current = _txtKartNo.Text;
                int selStart = _txtKartNo.SelectionStart;

                int digitsBeforeCaret = 0;
                for (int i = 0; i < selStart && i < current.Length; i++)
                {
                    if (char.IsDigit(current[i])) digitsBeforeCaret++;
                }

                var digits = new StringBuilder(16);
                foreach (char c in current)
                {
                    if (char.IsDigit(c))
                    {
                        digits.Append(c);
                        if (digits.Length == 16) break;
                    }
                }

                var formatted = new StringBuilder(19);
                for (int i = 0; i < digits.Length; i++)
                {
                    if (i > 0 && i % 4 == 0) formatted.Append(' ');
                    formatted.Append(digits[i]);
                }

                string result = formatted.ToString();
                if (result != current)
                {
                    _txtKartNo.Text = result;
                }

                int clampedDigits = Math.Min(digitsBeforeCaret, digits.Length);
                int newCaret = clampedDigits + (clampedDigits > 0 ? (clampedDigits - 1) / 4 : 0);
                if (clampedDigits > 0 && clampedDigits % 4 == 0 && newCaret < result.Length && selStart == current.Length)
                {
                    newCaret = result.Length;
                }
                _txtKartNo.SelectionStart = Math.Min(newCaret, result.Length);
            }
            finally
            {
                _formattingCard = false;
            }
        }

        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            if (!_chkSozlesme.Checked) { MessageBox.Show("Lütfen sözleşmeyi onaylayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(_txtAlici.Text) || string.IsNullOrWhiteSpace(_txtTel.Text) || string.IsNullOrWhiteSpace(_txtAdres.Text))
            {
                MessageBox.Show("Teslimat bilgileri eksik.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isPos = _cmbOdeme.SelectedIndex == 0;
            string siparisNo = "DNMK-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string maskedCard = "**** **** **** ****";

            if (isPos)
            {
                if (string.IsNullOrWhiteSpace(_txtKartSahibi.Text))
                {
                    MessageBox.Show("Lütfen kart üzerindeki ismi giriniz.", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtKartSahibi.Focus();
                    return;
                }

                var rawSb = new StringBuilder();
                foreach (char c in _txtKartNo.Text ?? "")
                {
                    if (char.IsDigit(c)) rawSb.Append(c);
                }
                string rawCard = rawSb.ToString();
                if (rawCard.Length != 16)
                {
                    MessageBox.Show("Lütfen 16 haneli geçerli bir kart numarası giriniz.", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtKartNo.Focus();
                    return;
                }

                if (!int.TryParse(_txtAy.Text.Trim(), out int ay) || ay < 1 || ay > 12)
                {
                    MessageBox.Show("Lütfen geçerli bir son kullanma ayı giriniz (01-12).", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtAy.Focus();
                    return;
                }

                if (!int.TryParse(_txtYil.Text.Trim(), out int yil) || _txtYil.Text.Trim().Length != 4 || yil < DateTime.Now.Year || yil > DateTime.Now.Year + 20)
                {
                    MessageBox.Show("Lütfen geçerli bir son kullanma yılı giriniz.", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtYil.Focus();
                    return;
                }

                string cvc = (_txtCvc.Text ?? "").Trim();
                if (cvc.Length < 3 || cvc.Length > 4)
                {
                    MessageBox.Show("Lütfen 3 veya 4 haneli CVC güvenlik kodunu giriniz.", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtCvc.Focus();
                    return;
                }

                maskedCard = rawCard.Substring(0, 4) + " **** **** " + rawCard.Substring(rawCard.Length - 4);
                if (rawCard.EndsWith("0000"))
                {
                    try
                    {
                        DbHelper.ExecuteStoredProcedureScalar("sp_SanalPosLog_Ekle",
                            DbHelper.Param("@SiparisId", DBNull.Value),
                            DbHelper.Param("@SiparisNo", siparisNo),
                            DbHelper.Param("@KartSahibi", _txtKartSahibi.Text.Trim()),
                            DbHelper.Param("@MaskeliKartNo", maskedCard),
                            DbHelper.Param("@Tutar", _genelToplam),
                            DbHelper.Param("@IslemSonucu", "BAŞARISIZ"),
                            DbHelper.Param("@HataMesaji", "Kart limiti yetersiz"));
                    }
                    catch { }
                    MessageBox.Show("Kart limiti yetersiz (Ödeme reddedildi).", "Ödeme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                string odemeText = isPos ? "PayTR Sanal POS" : "Kurumsal Havale / EFT";
                string durumText = isPos ? "Hazırlanıyor" : "Havale/EFT Bekleniyor";

                object sipIdObj = DbHelper.ExecuteStoredProcedureScalar("sp_Siparis_Ekle",
                    DbHelper.Param("@SiparisNo", siparisNo),
                    DbHelper.Param("@MusteriId", _user.Id),
                    DbHelper.Param("@OdemeYontemi", odemeText),
                    DbHelper.Param("@Durum", durumText),
                    DbHelper.Param("@AliciAdSoyad", _txtAlici.Text.Trim()),
                    DbHelper.Param("@Telefon", _txtTel.Text.Trim()),
                    DbHelper.Param("@TeslimatAdresi", _txtAdres.Text.Trim()),
                    DbHelper.Param("@Il", _txtIl.Text.Trim()),
                    DbHelper.Param("@Ilce", _txtIlce.Text.Trim()),
                    DbHelper.Param("@FirmaAdi", _txtFirma.Text.Trim()),
                    DbHelper.Param("@VergiDairesi", _txtVergiD.Text.Trim()),
                    DbHelper.Param("@VergiNo", _txtVergiNo.Text.Trim()),
                    DbHelper.Param("@FaturaTuru", _cmbFaturaTuru.SelectedItem?.ToString() ?? "Kurumsal E-Fatura"));

                int siparisId = Convert.ToInt32(sipIdObj);

                foreach (var item in _items)
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_SiparisDetay_Ekle",
                        DbHelper.Param("@SiparisId", siparisId),
                        DbHelper.Param("@UrunId", item.UrunId),
                        DbHelper.Param("@Adet", item.Adet),
                        DbHelper.Param("@BirimFiyat", item.BirimFiyat));
                }

                if (isPos)
                {
                    DbHelper.ExecuteStoredProcedureScalar("sp_SanalPosLog_Ekle",
                        DbHelper.Param("@SiparisId", siparisId),
                        DbHelper.Param("@SiparisNo", siparisNo),
                        DbHelper.Param("@KartSahibi", _txtKartSahibi.Text.Trim()),
                        DbHelper.Param("@MaskeliKartNo", maskedCard),
                        DbHelper.Param("@Tutar", _genelToplam),
                        DbHelper.Param("@IslemSonucu", "BAŞARILI"),
                        DbHelper.Param("@HataMesaji", DBNull.Value));

                    DbHelper.ExecuteStoredProcedureScalar("sp_Satis_Ekle",
                        DbHelper.Param("@FaturaNo", "FTR-" + DateTime.Now.ToString("yyyyMMddHHmmss")),
                        DbHelper.Param("@SiparisId", siparisId),
                        DbHelper.Param("@MusteriId", _user.Id),
                        DbHelper.Param("@SatisTutari", _genelToplam + _toplamIndirim),
                        DbHelper.Param("@IndirimTutari", _toplamIndirim),
                        DbHelper.Param("@OdemeTuru", "Sanal POS"),
                        DbHelper.Param("@OdemeDurumu", "Ödendi"));
                }

                DbHelper.ExecuteStoredProcedureScalar("sp_Sepet_Temizle", DbHelper.Param("@MusteriId", _user.Id));

                OrderCompleted = true;
                CreatedOrderNo = siparisNo;
                MessageBox.Show($"Siparişiniz başarıyla oluşturuldu!\n\nSipariş Numarası: {siparisNo}\nTutar: {_genelToplam:N2} ₺", "Sipariş Onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş oluşturulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

