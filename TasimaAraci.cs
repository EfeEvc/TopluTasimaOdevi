namespace TopluTasimaOdevi
{
    abstract class TasimaAraci
    {
        public int Kapasite { get; set; }
        public string GuzergahNo { get; set; }

        protected TasimaAraci(int kapasite, string guzergahNo)
        {
            Kapasite = kapasite;
            GuzergahNo = guzergahNo;
        }

        public abstract string YolcuAl();
        public abstract string UcretTahsilEt();
    }
}
