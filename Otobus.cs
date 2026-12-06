namespace TopluTasimaOdevi
{
    class Otobus : TasimaAraci
    {
        public Otobus(int kapasite, string guzergahNo) : base(kapasite, guzergahNo)
        {
        }

        public override string YolcuAl()
        {
            return $"Otobüs ({GuzergahNo} hattı, {Kapasite} kişilik) durağa yanaştı ve yolcu alıyor.";
        }

        public override string UcretTahsilEt()
        {
            return "Otobüs: Kart okuyucu ile ücret tahsil edildi.";
        }
    }
}
