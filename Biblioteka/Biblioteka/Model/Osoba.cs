namespace Biblioteka.Model
{
    abstract class Osoba
    {
        private string _imie;
        private string _nazwisko;

        public int Id { get; set; }

        public string Imie
        {
            get { return _imie; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Imię nie może być puste.");
                }
                _imie = value.Trim();
            }
        }

        public string Nazwisko
        {
            get { return _nazwisko; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwisko nie może być puste.");
                }
                _nazwisko = value.Trim();
            }
        }

        protected Osoba(int id, string imie, string nazwisko)
        {
            Id = id;
            Imie = imie;
            Nazwisko = nazwisko;
        }

        public virtual string Pelne_Imie()
        {
            return Imie + " " + Nazwisko;
        }

        public abstract string Pobierz_Opis();

        public override string ToString()
        {
            return Pobierz_Opis();
        }
    }
}
