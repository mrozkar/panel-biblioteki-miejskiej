namespace Biblioteka.Model
{
    class Czasopismo : Pozycja
    {
        private const decimal Stawka_Dzienna = 0.30m;
        private const decimal Kara_Maksymalna = 10.00m;

        public string ISSN { get; set; }
        public int Numer_Wydania { get; set; }

        public Czasopismo(int id, string tytul, int rok_wydania, string issn, int numer_wydania)
            : base(id, tytul, rok_wydania)
        {
            if (string.IsNullOrWhiteSpace(issn))
            {
                throw new ArgumentException("Czasopismo musi mieć numer ISSN.");
            }
            ISSN = issn.Trim();
            Numer_Wydania = numer_wydania;
        }

        public override string Pobierz_Typ()
        {
            return "Czasopismo";
        }

        public override string Pobierz_Szczegoly()
        {
            return "ISSN " + ISSN + ", nr " + Numer_Wydania + "/" + Rok_Wydania;
        }

        public override int Dni_Wypozyczenia()
        {
            return 14;
        }

        // Kara za czasopismo nie moze przekroczyc kwoty maksymalnej
        public override decimal Oblicz_Kare(int dni_opoznienia)
        {
            if (dni_opoznienia <= 0)
            {
                return 0;
            }
            decimal kara = dni_opoznienia * Stawka_Dzienna;
            return Math.Min(kara, Kara_Maksymalna);
        }
    }
}
