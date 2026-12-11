namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private ComboBox cmbKaynak = new ComboBox();
        private ComboBox cmbHedef = new ComboBox();
        private TextBox txtMetin = new TextBox();
        private TextBox txtSonuc = new TextBox();
        private Button btnCevir = new Button();
        private Label lblDurum = new Label();

        private readonly CeviriServisi servis = new CeviriServisi();

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            DilleriYukle(cmbKaynak, 0);
            DilleriYukle(cmbHedef, 1);
        }

        private void ArayuzuOlustur()
        {
            Text = "Çeviri Uygulaması";
            ClientSize = new Size(500, 420);

            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.SetBounds(20, 20, 210, 28);

            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.SetBounds(270, 20, 210, 28);

            txtMetin.Multiline = true;
            txtMetin.SetBounds(20, 65, 460, 100);

            btnCevir.Text = "Çevir";
            btnCevir.SetBounds(20, 180, 460, 35);
            btnCevir.Click += btnCevir_Click;

            txtSonuc.Multiline = true;
            txtSonuc.ReadOnly = true;
            txtSonuc.SetBounds(20, 230, 460, 100);

            lblDurum.Text = "";
            lblDurum.SetBounds(20, 345, 460, 50);
            // Renkler ve yazı tipleri
            BackColor = Color.FromArgb(230, 240, 250);   // açık mavi arka plan
            Font = new Font("Segoe UI", 11);

            btnCevir.BackColor = Color.FromArgb(0, 120, 215);  // mavi buton
            btnCevir.ForeColor = Color.White;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.Cursor = Cursors.Hand;

            txtMetin.BackColor = Color.White;
            txtSonuc.BackColor = Color.FromArgb(255, 250, 225); // açık sarı sonuç kutusu

            lblDurum.ForeColor = Color.FromArgb(30, 90, 60);    // koyu yeşil durum yazısı
            Controls.AddRange(new Control[]
            {
                cmbKaynak, cmbHedef, txtMetin, btnCevir, txtSonuc, lblDurum
            });
        }

        private void DilleriYukle(ComboBox kutu, int secili)
        {
            kutu.Items.AddRange(new object[]
            {
                new Dil("Türkçe", "tr"),
                new Dil("İngilizce", "en"),
                new Dil("Almanca", "de"),
                new Dil("Fransızca", "fr"),
                new Dil("İspanyolca", "es")
            });
            kutu.SelectedIndex = secili;
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            string metin = txtMetin.Text.Trim();
            Dil kaynak = (Dil)cmbKaynak.SelectedItem!;
            Dil hedef = (Dil)cmbHedef.SelectedItem!;

            if (metin == "")
            {
                MessageBox.Show("Lütfen çevrilecek metni girin.");
                return;
            }
            if (kaynak.Kod == hedef.Kod)
            {
                MessageBox.Show("Kaynak ve hedef dil farklı olmalı.");
                return;
            }

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor...";
            txtSonuc.Clear();

            try
            {
                txtSonuc.Text = await servis.CevirAsync(metin, kaynak.Kod, hedef.Kod);
                lblDurum.Text = "Tamamlandı.";
            }
            catch (HttpRequestException)
            {
                lblDurum.Text = "Bağlantı hatası. İnternetinizi kontrol edin.";
            }
            catch (TaskCanceledException)
            {
                lblDurum.Text = "Servis zamanında cevap vermedi.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata: " + ex.Message;
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }
    }

    public class Dil
    {
        public string Ad { get; }
        public string Kod { get; }

        public Dil(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }

        public override string ToString() => Ad;
    }
}