namespace TopluTasimaOdevi
{
    class Metro : TasimaAraci
    {
        public Metro(int kapasite, string guzergahNo) : base(kapasite, guzergahNo)
        {
        }

        public override string YolcuAl()
        {
            return $"Metro ({GuzergahNo} hattı, {Kapasite} kişilik) istasyonda kapıları açtı ve yolcu alıyor.";
        }

        public override string UcretTahsilEt()
        {
            return "Metro: Turnike ile ücret tahsil edildi.";
        }
    }
}
