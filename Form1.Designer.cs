namespace TopluTasimaOdevi;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private TabControl tabControl1;
    private TabPage tabPage1;
    private TabPage tabPage2;

    // 1. Soru Kontrolleri
    private Label lblAracTipi;
    private ComboBox cmbAracTipi;
    private Label lblGuzergah;
    private TextBox txtGuzergah;
    private Label lblKapasite;
    private TextBox txtKapasite;
    private Button btnYolcuAl;
    private Button btnUcretTahsilEt;
    private ListBox lstSonuc;

    // 2. Soru Kontrolleri
    private Label lblHayvanTuru;
    private ComboBox cmbHayvanTuru;
    private Label lblHayvanAdi;
    private TextBox txtHayvanAdi;
    private Button btnSesCikar;
    private ListBox lstHayvanSonuc;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabControl1 = new TabControl();
        tabPage1 = new TabPage();
        tabPage2 = new TabPage();

        lblAracTipi = new Label();
        cmbAracTipi = new ComboBox();
        lblGuzergah = new Label();
        txtGuzergah = new TextBox();
        lblKapasite = new Label();
        txtKapasite = new TextBox();
        btnYolcuAl = new Button();
        btnUcretTahsilEt = new Button();
        lstSonuc = new ListBox();

        lblHayvanTuru = new Label();
        cmbHayvanTuru = new ComboBox();
        lblHayvanAdi = new Label();
        txtHayvanAdi = new TextBox();
        btnSesCikar = new Button();
        lstHayvanSonuc = new ListBox();

        tabControl1.SuspendLayout();
        tabPage1.SuspendLayout();
        tabPage2.SuspendLayout();
        SuspendLayout();

        // tabControl1
        tabControl1.Controls.Add(tabPage1);
        tabControl1.Controls.Add(tabPage2);
        tabControl1.Dock = DockStyle.Fill;
        tabControl1.Location = new Point(0, 0);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new Size(520, 400);

        // tabPage1
        tabPage1.Controls.Add(lblAracTipi);
        tabPage1.Controls.Add(cmbAracTipi);
        tabPage1.Controls.Add(lblGuzergah);
        tabPage1.Controls.Add(txtGuzergah);
        tabPage1.Controls.Add(lblKapasite);
        tabPage1.Controls.Add(txtKapasite);
        tabPage1.Controls.Add(btnYolcuAl);
        tabPage1.Controls.Add(btnUcretTahsilEt);
        tabPage1.Controls.Add(lstSonuc);
        tabPage1.Location = new Point(4, 24);
        tabPage1.Name = "tabPage1";
        tabPage1.Padding = new Padding(3);
        tabPage1.Size = new Size(512, 372);
        tabPage1.Text = "1. Soru: Toplu Taşıma";
        tabPage1.UseVisualStyleBackColor = true;

        // lblAracTipi
        lblAracTipi.AutoSize = true;
        lblAracTipi.Location = new Point(20, 25);
        lblAracTipi.Name = "lblAracTipi";
        lblAracTipi.Size = new Size(65, 15);
        lblAracTipi.Text = "Araç Tipi:";

        // cmbAracTipi
        cmbAracTipi.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAracTipi.Items.AddRange(new object[] { "Otobüs", "Metro" });
        cmbAracTipi.Location = new Point(115, 22);
        cmbAracTipi.Name = "cmbAracTipi";
        cmbAracTipi.Size = new Size(180, 23);
        cmbAracTipi.SelectedIndex = 0;

        // lblGuzergah
        lblGuzergah.AutoSize = true;
        lblGuzergah.Location = new Point(20, 65);
        lblGuzergah.Name = "lblGuzergah";
        lblGuzergah.Size = new Size(80, 15);
        lblGuzergah.Text = "Güzergah No:";

        // txtGuzergah
        txtGuzergah.Location = new Point(115, 62);
        txtGuzergah.Name = "txtGuzergah";
        txtGuzergah.Size = new Size(180, 23);
        txtGuzergah.Text = "34A";

        // lblKapasite
        lblKapasite.AutoSize = true;
        lblKapasite.Location = new Point(20, 105);
        lblKapasite.Name = "lblKapasite";
        lblKapasite.Size = new Size(55, 15);
        lblKapasite.Text = "Kapasite:";

        // txtKapasite
        txtKapasite.Location = new Point(115, 102);
        txtKapasite.Name = "txtKapasite";
        txtKapasite.Size = new Size(180, 23);
        txtKapasite.Text = "50";

        // btnYolcuAl
        btnYolcuAl.Location = new Point(20, 145);
        btnYolcuAl.Name = "btnYolcuAl";
        btnYolcuAl.Size = new Size(130, 32);
        btnYolcuAl.Text = "Yolcu Al";
        btnYolcuAl.Click += btnYolcuAl_Click;

        // btnUcretTahsilEt
        btnUcretTahsilEt.Location = new Point(165, 145);
        btnUcretTahsilEt.Name = "btnUcretTahsilEt";
        btnUcretTahsilEt.Size = new Size(130, 32);
        btnUcretTahsilEt.Text = "Ücret Tahsil Et";
        btnUcretTahsilEt.Click += btnUcretTahsilEt_Click;

        // lstSonuc
        lstSonuc.Location = new Point(20, 195);
        lstSonuc.Name = "lstSonuc";
        lstSonuc.Size = new Size(465, 150);

        // tabPage2
        tabPage2.Controls.Add(lblHayvanTuru);
        tabPage2.Controls.Add(cmbHayvanTuru);
        tabPage2.Controls.Add(lblHayvanAdi);
        tabPage2.Controls.Add(txtHayvanAdi);
        tabPage2.Controls.Add(btnSesCikar);
        tabPage2.Controls.Add(lstHayvanSonuc);
        tabPage2.Location = new Point(4, 24);
        tabPage2.Name = "tabPage2";
        tabPage2.Padding = new Padding(3);
        tabPage2.Size = new Size(512, 372);
        tabPage2.Text = "2. Soru: Hayvan Sesleri";
        tabPage2.UseVisualStyleBackColor = true;

        // lblHayvanTuru
        lblHayvanTuru.AutoSize = true;
        lblHayvanTuru.Location = new Point(20, 25);
        lblHayvanTuru.Name = "lblHayvanTuru";
        lblHayvanTuru.Size = new Size(75, 15);
        lblHayvanTuru.Text = "Hayvan Türü:";

        // cmbHayvanTuru
        cmbHayvanTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHayvanTuru.Items.AddRange(new object[] { "Köpek", "Ördek" });
        cmbHayvanTuru.Location = new Point(115, 22);
        cmbHayvanTuru.Name = "cmbHayvanTuru";
        cmbHayvanTuru.Size = new Size(180, 23);
        cmbHayvanTuru.SelectedIndex = 0;

        // lblHayvanAdi
        lblHayvanAdi.AutoSize = true;
        lblHayvanAdi.Location = new Point(20, 65);
        lblHayvanAdi.Name = "lblHayvanAdi";
        lblHayvanAdi.Size = new Size(72, 15);
        lblHayvanAdi.Text = "Hayvan Adı:";

        // txtHayvanAdi
        txtHayvanAdi.Location = new Point(115, 62);
        txtHayvanAdi.Name = "txtHayvanAdi";
        txtHayvanAdi.Size = new Size(180, 23);
        txtHayvanAdi.Text = "Karabaş";

        // btnSesCikar
        btnSesCikar.Location = new Point(20, 105);
        btnSesCikar.Name = "btnSesCikar";
        btnSesCikar.Size = new Size(140, 32);
        btnSesCikar.Text = "Ses Çıkar";
        btnSesCikar.Click += btnSesCikar_Click;

        // lstHayvanSonuc
        lstHayvanSonuc.Location = new Point(20, 155);
        lstHayvanSonuc.Name = "lstHayvanSonuc";
        lstHayvanSonuc.Size = new Size(465, 190);

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, 400);
        Controls.Add(tabControl1);
        Name = "Form1";
        Text = "OOP Ödevi";
        tabControl1.ResumeLayout(false);
        tabPage1.ResumeLayout(false);
        tabPage1.PerformLayout();
        tabPage2.ResumeLayout(false);
        tabPage2.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
