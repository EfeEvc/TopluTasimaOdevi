namespace TopluTasimaOdevi;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // 1. Soru: Toplu Taşıma
    private TasimaAraci? AracOlustur()
    {
        if (!int.TryParse(txtKapasite.Text, out int kapasite) || kapasite <= 0)
        {
            MessageBox.Show("Geçerli bir kapasite giriniz.");
            return null;
        }

        string guzergah = txtGuzergah.Text.Trim();
        if (string.IsNullOrEmpty(guzergah))
        {
            MessageBox.Show("Güzergah numarası giriniz.");
            return null;
        }

        if (cmbAracTipi.SelectedItem?.ToString() == "Metro")
        {
            return new Metro(kapasite, guzergah);
        }

        return new Otobus(kapasite, guzergah);
    }

    private void btnYolcuAl_Click(object? sender, EventArgs e)
    {
        TasimaAraci? arac = AracOlustur();
        if (arac != null)
        {
            lstSonuc.Items.Add(arac.YolcuAl());
        }
    }

    private void btnUcretTahsilEt_Click(object? sender, EventArgs e)
    {
        TasimaAraci? arac = AracOlustur();
        if (arac != null)
        {
            lstSonuc.Items.Add(arac.UcretTahsilEt());
        }
    }

    // 2. Soru: Hayvan Sesleri
    private void btnSesCikar_Click(object? sender, EventArgs e)
    {
        string ad = txtHayvanAdi.Text.Trim();
        if (string.IsNullOrEmpty(ad))
        {
            MessageBox.Show("Hayvan adı giriniz.");
            return;
        }

        Hayvan hayvan;
        if (cmbHayvanTuru.SelectedItem?.ToString() == "Ördek")
        {
            hayvan = new Ordek(ad);
        }
        else
        {
            hayvan = new Kopek(ad);
        }

        lstHayvanSonuc.Items.Add(hayvan.SesCikar());
    }
}
