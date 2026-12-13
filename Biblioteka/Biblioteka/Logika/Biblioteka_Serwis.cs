using Biblioteka.Dane;
using Biblioteka.Model;

namespace Biblioteka.Logika
{
    class Biblioteka_Serwis
    {
        private Czytelnicy_Repozytorium _czytelnicy = new Czytelnicy_Repozytorium();
        private Egzemplarze_Repozytorium _egzemplarze = new Egzemplarze_Repozytorium();
        private Pozycje_Repozytorium _pozycje = new Pozycje_Repozytorium();
        private Wypozyczenia_Repozytorium _wypozyczenia = new Wypozyczenia_Repozytorium();
        private Rezerwacje_Repozytorium _rezerwacje = new Rezerwacje_Repozytorium();
        private Kary_Repozytorium _kary = new Kary_Repozytorium();

        // Funkcja do sprawdzania czy czytelnik moze cos wypozyczyc
        public void Sprawdz_Czytelnika(Czytelnik czytelnik)
        {
            if (!czytelnik.Czy_Karta_Wazna())
            {
                throw new Blad_Biblioteki("Karta czytelnika straciła ważność " + czytelnik.Data_Waznosci_Karty.ToShortDateString() + ".");
            }

            decimal kary = _kary.Suma_Niezaplaconych(czytelnik.Id);
            if (kary > 0)
            {
                throw new Blad_Biblioteki("Czytelnik ma niezapłacone kary: " + kary.ToString("0.00") + " zł.");
            }

            if (_wypozyczenia.Ile_Aktywnych(czytelnik.Id) >= Czytelnik.Limit_Wypozyczen)
            {
                throw new Blad_Biblioteki("Czytelnik ma już " + Czytelnik.Limit_Wypozyczen + " wypożyczonych pozycji.");
            }
        }

        // Funkcja do wypozyczania egzemplarza, zwraca termin zwrotu
        public DateTime Wypozycz(int id_czytelnika, int id_egzemplarza)
        {
            Czytelnik czytelnik = _czytelnicy.Pobierz(id_czytelnika);
            Egzemplarz egzemplarz = _egzemplarze.Pobierz(id_egzemplarza);

            if (czytelnik == null || egzemplarz == null)
            {
                throw new Blad_Biblioteki("Nie znaleziono czytelnika lub egzemplarza.");
            }
            if (!egzemplarz.Czy_Dostepny())
            {
                throw new Blad_Biblioteki("Egzemplarz " + egzemplarz.Sygnatura + " nie jest dostępny.");
            }

            Sprawdz_Czytelnika(czytelnik);

            // sprawdzenie rezerwacji innych czytelnikow
            List<Rezerwacja> rezerwacje = _rezerwacje.Pobierz_Aktywne_Dla_Pozycji(egzemplarz.Id_Pozycji);
            Rezerwacja rezerwacja_czytelnika = null;
            int rezerwacje_innych = 0;

            foreach (Rezerwacja rezerwacja in rezerwacje)
            {
                if (rezerwacja.Id_Czytelnika == czytelnik.Id)
                {
                    rezerwacja_czytelnika = rezerwacja;
                }
                else
                {
                    rezerwacje_innych++;
                }
            }

            if (rezerwacja_czytelnika == null && rezerwacje_innych >= _egzemplarze.Ile_Dostepnych(egzemplarz.Id_Pozycji))
            {
                throw new Blad_Biblioteki("Wszystkie dostępne egzemplarze tej pozycji są zarezerwowane przez innych czytelników.");
            }

            Pozycja pozycja = _pozycje.Pobierz(egzemplarz.Id_Pozycji);
            DateTime termin = DateTime.Today.AddDays(pozycja.Dni_Wypozyczenia());

            Wypozyczenie wypozyczenie = new Wypozyczenie(0, egzemplarz.Id, czytelnik.Id, DateTime.Today, termin, null);
            _wypozyczenia.Dodaj(wypozyczenie);
            _egzemplarze.Zmien_Status(egzemplarz.Id, Egzemplarz.Wypozyczony);

            if (rezerwacja_czytelnika != null)
            {
                rezerwacja_czytelnika.Zrealizuj();
                _rezerwacje.Zapisz_Status(rezerwacja_czytelnika);
            }

            return termin;
        }

        // Funkcja do sprawdzenia jaka bedzie kara przy zwrocie dzisiaj (nic nie zapisuje)
        public decimal Oblicz_Kare_Przy_Zwrocie(Wypozyczenie wypozyczenie)
        {
            Pozycja pozycja = _pozycje.Pobierz_Po_Egzemplarzu(wypozyczenie.Id_Egzemplarza);
            return pozycja.Oblicz_Kare(wypozyczenie.Dni_Opoznienia());
        }

        // Funkcja do zwrotu egzemplarza, zwraca naliczona kare (0 jak nie ma)
        public decimal Zwroc(int id_wypozyczenia)
        {
            Wypozyczenie wypozyczenie = _wypozyczenia.Pobierz(id_wypozyczenia);

            if (wypozyczenie == null)
            {
                throw new Blad_Biblioteki("Nie znaleziono wypożyczenia.");
            }
            if (wypozyczenie.Czy_Zwrocone())
            {
                throw new Blad_Biblioteki("To wypożyczenie zostało już zwrócone.");
            }

            wypozyczenie.Data_Zwrotu = DateTime.Today;
            _wypozyczenia.Zapisz_Zwrot(wypozyczenie);
            _egzemplarze.Zmien_Status(wypozyczenie.Id_Egzemplarza, Egzemplarz.Dostepny);

            // kara liczona inaczej dla kazdego typu pozycji
            Pozycja pozycja = _pozycje.Pobierz_Po_Egzemplarzu(wypozyczenie.Id_Egzemplarza);
            decimal kwota = pozycja.Oblicz_Kare(wypozyczenie.Dni_Opoznienia());

            if (kwota > 0)
            {
                Kara kara = new Kara(0, wypozyczenie.Id, kwota, DateTime.Today, false, null);
                _kary.Dodaj(kara);
            }

            return kwota;
        }

        // Funkcja do przedluzania wypozyczenia (tylko gdy nikt nie czeka na pozycje)
        public DateTime Przedluz(int id_wypozyczenia)
        {
            Wypozyczenie wypozyczenie = _wypozyczenia.Pobierz(id_wypozyczenia);

            if (wypozyczenie == null || wypozyczenie.Czy_Zwrocone())
            {
                throw new Blad_Biblioteki("Można przedłużyć tylko aktywne wypożyczenie.");
            }
            if (wypozyczenie.Dni_Opoznienia() > 0)
            {
                throw new Blad_Biblioteki("Nie można przedłużyć przetrzymanego wypożyczenia.");
            }

            Pozycja pozycja = _pozycje.Pobierz_Po_Egzemplarzu(wypozyczenie.Id_Egzemplarza);

            if (_rezerwacje.Pobierz_Aktywne_Dla_Pozycji(pozycja.Id).Count > 0)
            {
                throw new Blad_Biblioteki("Na tę pozycję czekają inni czytelnicy.");
            }

            wypozyczenie.Termin_Zwrotu = wypozyczenie.Termin_Zwrotu.AddDays(pozycja.Dni_Wypozyczenia());
            _wypozyczenia.Przedluz(wypozyczenie);

            return wypozyczenie.Termin_Zwrotu;
        }

        public void Zarezerwuj(int id_czytelnika, int id_pozycji)
        {
            Czytelnik czytelnik = _czytelnicy.Pobierz(id_czytelnika);

            if (!czytelnik.Czy_Karta_Wazna())
            {
                throw new Blad_Biblioteki("Karta czytelnika straciła ważność.");
            }
            if (_egzemplarze.Ile_Dostepnych(id_pozycji) > 0)
            {
                throw new Blad_Biblioteki("Ta pozycja ma dostępne egzemplarze, można ją od razu wypożyczyć.");
            }

            foreach (Rezerwacja rezerwacja in _rezerwacje.Pobierz_Aktywne_Dla_Pozycji(id_pozycji))
            {
                if (rezerwacja.Id_Czytelnika == id_czytelnika)
                {
                    throw new Blad_Biblioteki("Czytelnik ma już rezerwację na tę pozycję.");
                }
            }

            Rezerwacja nowa = new Rezerwacja(0, id_pozycji, id_czytelnika, DateTime.Today, Rezerwacja.Aktywna);
            _rezerwacje.Dodaj(nowa);
        }

        public void Anuluj_Rezerwacje(Rezerwacja rezerwacja)
        {
            rezerwacja.Anuluj();
            _rezerwacje.Zapisz_Status(rezerwacja);
        }

        public void Zaplac_Kare(Kara kara)
        {
            kara.Zaplac();
            _kary.Zapisz_Zaplate(kara);
        }
    }
}
