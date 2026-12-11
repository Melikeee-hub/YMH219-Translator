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

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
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

            txtSonuc.Multiline = true;
            txtSonuc.ReadOnly = true;
            txtSonuc.SetBounds(20, 230, 460, 100);

            lblDurum.Text = "";
            lblDurum.SetBounds(20, 345, 460, 50);

            Controls.AddRange(new Control[]
            {
                cmbKaynak, cmbHedef, txtMetin, btnCevir, txtSonuc, lblDurum
            });
        }
    }
}