namespace Biblioteka.Model
{
    class Czytelnik : Osoba
    {
        public const int Limit_Wypozyczen = 5;

        private string _numer_karty;

        public string Numer_Karty
        {
            get { return _numer_karty; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Numer karty nie może być pusty.");
                }
                _numer_karty = value.Trim().ToUpper();
            }
        }

        public string Email { get; set; }
        public string Telefon { get; set; }
        public DateTime Data_Waznosci_Karty { get; set; }

        public Czytelnik(int id, string imie, string nazwisko, string numer_karty, string email, string telefon, DateTime data_waznosci_karty)
            : base(id, imie, nazwisko)
        {
            Numer_Karty = numer_karty;
            Email = email;
            Telefon = telefon;
            Data_Waznosci_Karty = data_waznosci_karty;
        }

        // Funkcja do sprawdzania czy karta jest jeszcze wazna
        public bool Czy_Karta_Wazna()
        {
            return Data_Waznosci_Karty.Date >= DateTime.Today;
        }

        // Funkcja do liczenia nowej daty waznosci po przedluzeniu karty
        public static DateTime Data_Po_Przedluzeniu(DateTime obecna_data, int miesiace)
        {
            DateTime od_kiedy = obecna_data.Date;
            if (od_kiedy < DateTime.Today)
            {
                od_kiedy = DateTime.Today;
            }
            return od_kiedy.AddMonths(miesiace);
        }

        public override string Pobierz_Opis()
        {
            return Pelne_Imie() + " (" + Numer_Karty + ")";
        }
    }
}
