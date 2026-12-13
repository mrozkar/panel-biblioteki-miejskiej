namespace Biblioteka.Model
{
    class Autor : Osoba
    {
        public Autor(int id, string imie, string nazwisko)
            : base(id, imie, nazwisko)
        {
        }

        public override string Pobierz_Opis()
        {
            return Nazwisko + " " + Imie;
        }
    }
}
