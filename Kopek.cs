namespace TopluTasimaOdevi
{
    class Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad)
        {
        }

        public override string SesCikar()
        {
            return $"{Ad} (Köpek): Hav hav!";
        }
    }
}
