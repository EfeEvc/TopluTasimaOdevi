namespace TopluTasimaOdevi
{
    abstract class Hayvan
    {
        public string Ad { get; set; }

        protected Hayvan(string ad)
        {
            Ad = ad;
        }

        public abstract string SesCikar();
    }
}
