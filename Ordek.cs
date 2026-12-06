namespace TopluTasimaOdevi
{
    class Ordek : Hayvan
    {
        public Ordek(string ad) : base(ad)
        {
        }

        public override string SesCikar()
        {
            return $"{Ad} (Ördek): Vak vak!";
        }
    }
}
