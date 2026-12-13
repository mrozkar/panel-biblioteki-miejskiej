namespace Biblioteka.Model
{
    class Audiobook : Pozycja
    {
        private const decimal Stawka_Dzienna = 1.00m;

        public int Czas_Trwania_Min { get; set; }
        public string Lektor { get; set; }

        public Audiobook(int id, string tytul, int rok_wydania, int czas_trwania_min, string lektor)
            : base(id, tytul, rok_wydania)
        {
            if (czas_trwania_min <= 0)
            {
                throw new ArgumentException("Czas trwania musi być większy od zera.");
            }
            Czas_Trwania_Min = czas_trwania_min;
            Lektor = lektor;
        }

        public override string Pobierz_Typ()
        {
            return "Audiobook";
        }

        public override string Pobierz_Szczegoly()
        {
            int godziny = Czas_Trwania_Min / 60;
            int minuty = Czas_Trwania_Min % 60;
            string tekst = godziny + " h " + minuty + " min";
            if (!string.IsNullOrWhiteSpace(Lektor))
            {
                tekst += ", czyta " + Lektor;
            }
            return tekst;
        }

        public override int Dni_Wypozyczenia()
        {
            return 21;
        }

        public override decimal Oblicz_Kare(int dni_opoznienia)
        {
            if (dni_opoznienia <= 0)
            {
                return 0;
            }
            return dni_opoznienia * Stawka_Dzienna;
        }
    }
}
