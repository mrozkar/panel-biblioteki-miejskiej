namespace Biblioteka.Model
{
    class Wydawnictwo
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public string Miasto { get; set; }

        public Wydawnictwo(int id, string nazwa, string miasto)
        {
            Id = id;
            Nazwa = nazwa;
            Miasto = miasto;
        }

        public override string ToString()
        {
            return Nazwa;
        }
    }
}
