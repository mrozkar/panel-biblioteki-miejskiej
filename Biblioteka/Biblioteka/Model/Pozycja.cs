namespace Biblioteka.Model
{
    abstract class Pozycja
    {
        private string _tytul;
        private int _rok_wydania;

        public int Id { get; set; }

        public string Tytul
        {
            get { return _tytul; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tytuł nie może być pusty.");
                }
                _tytul = value.Trim();
            }
        }

        public int Rok_Wydania
        {
            get { return _rok_wydania; }
            set
            {
                if (value < 1450 || value > DateTime.Today.Year + 1)
                {
                    throw new ArgumentException("Niepoprawny rok wydania.");
                }
                _rok_wydania = value;
            }
        }

        public int Id_Kategorii { get; set; }
        public int Id_Wydawnictwa { get; set; }
        public string Kategoria { get; set; }
        public string Wydawnictwo { get; set; }
        public string Autorzy { get; set; }
        public List<int> Id_Autorow { get; set; }

        public string Typ
        {
            get { return Pobierz_Typ(); }
        }

        public string Szczegoly
        {
            get { return Pobierz_Szczegoly(); }
        }

        public int Dostepne { get; set; }

        protected Pozycja(int id, string tytul, int rok_wydania)
        {
            Id = id;
            Tytul = tytul;
            Rok_Wydania = rok_wydania;
            Id_Autorow = new List<int>();
        }

        public abstract string Pobierz_Typ();
        public abstract string Pobierz_Szczegoly();
        public abstract int Dni_Wypozyczenia();
        public abstract decimal Oblicz_Kare(int dni_opoznienia);

        public override string ToString()
        {
            return Tytul + " [" + Typ + "]";
        }
    }
}
