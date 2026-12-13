namespace Biblioteka.Model
{
    class Rezerwacja
    {
        public const string Aktywna = "Aktywna";
        public const string Zrealizowana = "Zrealizowana";
        public const string Anulowana = "Anulowana";

        public int Id { get; set; }
        public int Id_Pozycji { get; set; }
        public int Id_Czytelnika { get; set; }
        public string Tytul { get; set; }
        public string Czytelnik { get; set; }
        public DateTime Data_Rezerwacji { get; set; }
        public string Status { get; private set; }

        public Rezerwacja(int id, int id_pozycji, int id_czytelnika, DateTime data_rezerwacji, string status)
        {
            Id = id;
            Id_Pozycji = id_pozycji;
            Id_Czytelnika = id_czytelnika;
            Data_Rezerwacji = data_rezerwacji;
            Status = status;
        }

        public void Anuluj()
        {
            if (Status != Aktywna)
            {
                throw new InvalidOperationException("Można anulować tylko aktywną rezerwację.");
            }
            Status = Anulowana;
        }

        public void Zrealizuj()
        {
            if (Status != Aktywna)
            {
                throw new InvalidOperationException("Rezerwacja nie jest aktywna.");
            }
            Status = Zrealizowana;
        }
    }
}
