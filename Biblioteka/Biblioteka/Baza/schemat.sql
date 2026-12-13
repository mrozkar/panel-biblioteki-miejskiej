-- Schemat bazy danych biblioteki miejskiej (SQLite)

CREATE TABLE Kategorie (
    Id_Kategorii INTEGER PRIMARY KEY AUTOINCREMENT,
    Nazwa TEXT NOT NULL UNIQUE
);

CREATE TABLE Wydawnictwa (
    Id_Wydawnictwa INTEGER PRIMARY KEY AUTOINCREMENT,
    Nazwa TEXT NOT NULL UNIQUE,
    Miasto TEXT
);

CREATE TABLE Autorzy (
    Id_Autora INTEGER PRIMARY KEY AUTOINCREMENT,
    Imie TEXT NOT NULL,
    Nazwisko TEXT NOT NULL
);

CREATE TABLE Pozycje (
    Id_Pozycji INTEGER PRIMARY KEY AUTOINCREMENT,
    Tytul TEXT NOT NULL,
    Typ TEXT NOT NULL CHECK (Typ IN ('Ksiazka', 'Czasopismo', 'Audiobook')),
    Rok_Wydania INTEGER CHECK (Rok_Wydania BETWEEN 1450 AND 2100),
    Id_Kategorii INTEGER NOT NULL REFERENCES Kategorie(Id_Kategorii),
    Id_Wydawnictwa INTEGER REFERENCES Wydawnictwa(Id_Wydawnictwa),
    ISBN TEXT,
    Liczba_Stron INTEGER,
    ISSN TEXT,
    Numer_Wydania INTEGER,
    Czas_Trwania_Min INTEGER,
    Lektor TEXT,
    CHECK (Typ <> 'Ksiazka' OR ISBN IS NOT NULL),
    CHECK (Typ <> 'Czasopismo' OR ISSN IS NOT NULL),
    CHECK (Typ <> 'Audiobook' OR Czas_Trwania_Min IS NOT NULL)
);

CREATE TABLE Pozycje_Autorzy (
    Id_Pozycji INTEGER NOT NULL REFERENCES Pozycje(Id_Pozycji) ON DELETE CASCADE,
    Id_Autora INTEGER NOT NULL REFERENCES Autorzy(Id_Autora),
    PRIMARY KEY (Id_Pozycji, Id_Autora)
);

CREATE TABLE Egzemplarze (
    Id_Egzemplarza INTEGER PRIMARY KEY AUTOINCREMENT,
    Id_Pozycji INTEGER NOT NULL REFERENCES Pozycje(Id_Pozycji),
    Sygnatura TEXT NOT NULL UNIQUE,
    Status TEXT NOT NULL DEFAULT 'Dostepny' CHECK (Status IN ('Dostepny', 'Wypozyczony', 'Wycofany'))
);

CREATE TABLE Czytelnicy (
    Id_Czytelnika INTEGER PRIMARY KEY AUTOINCREMENT,
    Imie TEXT NOT NULL,
    Nazwisko TEXT NOT NULL,
    Numer_Karty TEXT NOT NULL UNIQUE,
    Email TEXT,
    Telefon TEXT,
    Data_Waznosci_Karty TEXT NOT NULL
);

CREATE TABLE Wypozyczenia (
    Id_Wypozyczenia INTEGER PRIMARY KEY AUTOINCREMENT,
    Id_Egzemplarza INTEGER NOT NULL REFERENCES Egzemplarze(Id_Egzemplarza),
    Id_Czytelnika INTEGER NOT NULL REFERENCES Czytelnicy(Id_Czytelnika),
    Data_Wypozyczenia TEXT NOT NULL,
    Termin_Zwrotu TEXT NOT NULL,
    Data_Zwrotu TEXT,
    CHECK (Termin_Zwrotu >= Data_Wypozyczenia),
    CHECK (Data_Zwrotu IS NULL OR Data_Zwrotu >= Data_Wypozyczenia)
);

CREATE TABLE Rezerwacje (
    Id_Rezerwacji INTEGER PRIMARY KEY AUTOINCREMENT,
    Id_Pozycji INTEGER NOT NULL REFERENCES Pozycje(Id_Pozycji),
    Id_Czytelnika INTEGER NOT NULL REFERENCES Czytelnicy(Id_Czytelnika),
    Data_Rezerwacji TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Aktywna' CHECK (Status IN ('Aktywna', 'Zrealizowana', 'Anulowana'))
);

CREATE TABLE Kary (
    Id_Kary INTEGER PRIMARY KEY AUTOINCREMENT,
    Id_Wypozyczenia INTEGER NOT NULL UNIQUE REFERENCES Wypozyczenia(Id_Wypozyczenia),
    Kwota REAL NOT NULL CHECK (Kwota > 0),
    Data_Naliczenia TEXT NOT NULL,
    Czy_Zaplacona INTEGER NOT NULL DEFAULT 0 CHECK (Czy_Zaplacona IN (0, 1)),
    Data_Zaplaty TEXT
);
