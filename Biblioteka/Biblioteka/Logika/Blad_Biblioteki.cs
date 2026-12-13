namespace Biblioteka.Logika
{
    // Wyjatek dla bledow wynikajacych z zasad biblioteki
    class Blad_Biblioteki : Exception
    {
        public Blad_Biblioteki(string komunikat)
            : base(komunikat)
        {
        }
    }
}
