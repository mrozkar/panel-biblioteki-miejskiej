namespace Biblioteka.Model
{
    class Egzemplarz
    {
        public const string Dostepny = "Dostepny";
        public const string Wypozyczony = "Wypozyczony";
        public const string Wycofany = "Wycofany";

        public int Id { get; set; }
        public int Id_Pozycji { get; set; }
        public string Sygnatura { get; set; }
        public string Status { get; set; }
        public string Tytul { get; set; }

        public Egzemplarz(int id, int id_pozycji, string sygnatura, string status)
        {
            Id = id;
            Id_Pozycji = id_pozycji;
            Sygnatura = sygnatura;
            Status = status;
        }

        public bool Czy_Dostepny()
        {
            return Status == Dostepny;
        }

        public override string ToString()
        {
            return Sygnatura + " - " + Tytul;
        }
    }
}
