namespace Biblioteka.Model
{
    class Ksiazka : Pozycja
    {
        private const decimal Stawka_Dzienna = 0.50m;

        public string ISBN { get; set; }
        public int Liczba_Stron { get; set; }

        public Ksiazka(int id, string tytul, int rok_wydania, string isbn, int liczba_stron)
            : base(id, tytul, rok_wydania)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("Książka musi mieć numer ISBN.");
            }
            ISBN = isbn.Trim();
            Liczba_Stron = liczba_stron;
        }

        public override string Pobierz_Typ()
        {
            return "Książka";
        }

        public override string Pobierz_Szczegoly()
        {
            return "ISBN " + ISBN + ", " + Liczba_Stron + " str.";
        }

        public override int Dni_Wypozyczenia()
        {
            return 30;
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
