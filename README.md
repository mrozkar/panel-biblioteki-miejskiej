# Panel zarządzania biblioteką miejską

Projekt z Programowania obiektowego. Aplikacja okienkowa (C#, Windows Forms) do katalogowania książek, czasopism i audiobooków, obsługi kart czytelników, wypożyczeń, rezerwacji oraz naliczania kar za przetrzymanie.

## Wymagania

- Windows 10/11
- .NET 10 SDK

## Uruchomienie

W Visual Studio 2026: otworzyć plik `Biblioteka/Biblioteka.slnx` i nacisnąć F5.

Z wiersza poleceń:

```
cd Biblioteka
dotnet run --project Biblioteka
```

Przy pierwszym uruchomieniu tworzy się plik bazy `biblioteka.db` (SQLite) z przykładowymi danymi. Żeby wrócić do danych początkowych, wystarczy usunąć ten plik.

## Struktura

- `Biblioteka/Biblioteka/Model` - klasy modelu
- `Biblioteka/Biblioteka/Dane` - połączenie z bazą i repozytoria
- `Biblioteka/Biblioteka/Logika` - zasady wypożyczania
- `Biblioteka/Biblioteka/Formularze` - okna aplikacji
- `Biblioteka/Biblioteka/Baza` - skrypty SQL
