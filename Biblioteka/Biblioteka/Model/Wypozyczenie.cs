namespace Biblioteka.Model
{
    class Wypozyczenie
    {
        public int Id { get; set; }
        public int Id_Egzemplarza { get; set; }
        public int Id_Czytelnika { get; set; }
        public string Sygnatura { get; set; }
        public string Tytul { get; set; }
        public string Czytelnik { get; set; }
        public DateTime Data_Wypozyczenia { get; set; }
        public DateTime Termin_Zwrotu { get; set; }
        public DateTime? Data_Zwrotu { get; set; }

        public string Status
        {
            get
            {
                if (Data_Zwrotu != null)
                {
                    return "Zwrócone";
                }
                if (Dni_Opoznienia() > 0)
                {
                    return "Przetrzymane";
                }
                return "Wypożyczone";
            }
        }

        public int Opoznienie_Dni
        {
            get { return Dni_Opoznienia(); }
        }

        public Wypozyczenie(int id, int id_egzemplarza, int id_czytelnika, DateTime data_wypozyczenia, DateTime termin_zwrotu, DateTime? data_zwrotu)
        {
            Id = id;
            Id_Egzemplarza = id_egzemplarza;
            Id_Czytelnika = id_czytelnika;
            Data_Wypozyczenia = data_wypozyczenia;
            Termin_Zwrotu = termin_zwrotu;
            Data_Zwrotu = data_zwrotu;
        }

        public bool Czy_Zwrocone()
        {
            return Data_Zwrotu != null;
        }

        // Funkcja do liczenia dni opoznienia (do dnia zwrotu albo do dzisiaj)
        public int Dni_Opoznienia()
        {
            DateTime koniec = Data_Zwrotu ?? DateTime.Today;
            int dni = (koniec.Date - Termin_Zwrotu.Date).Days;
            if (dni < 0)
            {
                return 0;
            }
            return dni;
        }
    }
}
