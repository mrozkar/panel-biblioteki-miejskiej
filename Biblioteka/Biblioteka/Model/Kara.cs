namespace Biblioteka.Model
{
    class Kara
    {
        public int Id { get; private set; }
        public int Id_Wypozyczenia { get; private set; }
        public string Czytelnik { get; set; }
        public string Tytul { get; set; }
        public decimal Kwota { get; private set; }
        public DateTime Data_Naliczenia { get; private set; }
        public bool Czy_Zaplacona { get; private set; }
        public DateTime? Data_Zaplaty { get; private set; }

        public Kara(int id, int id_wypozyczenia, decimal kwota, DateTime data_naliczenia, bool czy_zaplacona, DateTime? data_zaplaty)
        {
            if (kwota <= 0)
            {
                throw new ArgumentException("Kwota kary musi być większa od zera.");
            }
            Id = id;
            Id_Wypozyczenia = id_wypozyczenia;
            Kwota = Math.Round(kwota, 2);
            Data_Naliczenia = data_naliczenia;
            Czy_Zaplacona = czy_zaplacona;
            Data_Zaplaty = data_zaplaty;
        }

        // Funkcja do oznaczania kary jako zaplaconej
        public void Zaplac()
        {
            if (Czy_Zaplacona)
            {
                throw new InvalidOperationException("Ta kara jest już zapłacona.");
            }
            Czy_Zaplacona = true;
            Data_Zaplaty = DateTime.Today;
        }
    }
}
