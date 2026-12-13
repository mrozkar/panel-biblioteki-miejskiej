namespace Biblioteka.Model
{
    class Kategoria
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }

        public Kategoria(int id, string nazwa)
        {
            Id = id;
            Nazwa = nazwa;
        }

        public override string ToString()
        {
            return Nazwa;
        }
    }
}
