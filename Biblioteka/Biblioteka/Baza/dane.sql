-- Przykladowe dane do bazy biblioteki

INSERT INTO Kategorie (Nazwa) VALUES
('Powieść'),
('Fantastyka'),
('Kryminał'),
('Literatura faktu'),
('Popularnonaukowe'),
('Poezja'),
('Prasa');

INSERT INTO Wydawnictwa (Nazwa, Miasto) VALUES
('Znak', 'Kraków'),
('Wydawnictwo Literackie', 'Kraków'),
('SuperNOWA', 'Warszawa'),
('Czarne', 'Wołowiec'),
('Prószyński i S-ka', 'Warszawa'),
('Audioteka', 'Warszawa'),
('Burda Media Polska', 'Warszawa');

INSERT INTO Autorzy (Imie, Nazwisko) VALUES
('Bolesław', 'Prus'),
('Stanisław', 'Lem'),
('Andrzej', 'Sapkowski'),
('Olga', 'Tokarczuk'),
('Fiodor', 'Dostojewski'),
('Mariusz', 'Szczygieł'),
('Stephen', 'Hawking'),
('Adam', 'Mickiewicz');

-- Ksiazki
INSERT INTO Pozycje (Tytul, Typ, Rok_Wydania, Id_Kategorii, Id_Wydawnictwa, ISBN, Liczba_Stron) VALUES
('Lalka', 'Ksiazka', 2018, 1, 1, '978-83-240-5011-2', 680),
('Solaris', 'Ksiazka', 2021, 2, 2, '978-83-08-07213-4', 280),
('Ostatnie życzenie', 'Ksiazka', 2014, 2, 3, '978-83-7578-071-5', 332),
('Prowadź swój pług przez kości umarłych', 'Ksiazka', 2019, 3, 2, '978-83-08-06934-9', 312),
('Zbrodnia i kara', 'Ksiazka', 2015, 1, 1, '978-83-240-3388-7', 590),
('Gottland', 'Ksiazka', 2018, 4, 4, '978-83-8049-702-1', 304),
('Krótka historia czasu', 'Ksiazka', 2015, 5, 5, '978-83-7961-209-4', 256),
('Pan Tadeusz', 'Ksiazka', 2017, 6, 1, '978-83-240-4520-0', 400);

-- Czasopisma
INSERT INTO Pozycje (Tytul, Typ, Rok_Wydania, Id_Kategorii, Id_Wydawnictwa, ISSN, Numer_Wydania) VALUES
('Wiedza i Życie', 'Czasopismo', 2026, 7, 5, '0137-8929', 10),
('National Geographic Polska', 'Czasopismo', 2026, 7, 7, '1507-5761', 12),
('Świat Nauki', 'Czasopismo', 2026, 7, 5, '0867-6380', 11);

-- Audiobooki
INSERT INTO Pozycje (Tytul, Typ, Rok_Wydania, Id_Kategorii, Id_Wydawnictwa, Czas_Trwania_Min, Lektor) VALUES
('Solaris', 'Audiobook', 2020, 2, 6, 545, 'Adam Kowalczyk'),
('Ostatnie życzenie', 'Audiobook', 2019, 2, 6, 690, 'Marek Jasiński'),
('Lalka', 'Audiobook', 2021, 1, 6, 1260, 'Anna Wróbel');

INSERT INTO Pozycje_Autorzy (Id_Pozycji, Id_Autora) VALUES
(1, 1), (2, 2), (3, 3), (4, 4), (5, 5), (6, 6), (7, 7), (8, 8),
(12, 2), (13, 3), (14, 1);

INSERT INTO Egzemplarze (Id_Pozycji, Sygnatura, Status) VALUES
(1, 'K-001-1', 'Dostepny'),
(1, 'K-001-2', 'Wypozyczony'),
(2, 'K-002-1', 'Dostepny'),
(2, 'K-002-2', 'Dostepny'),
(3, 'K-003-1', 'Wypozyczony'),
(4, 'K-004-1', 'Wypozyczony'),
(4, 'K-004-2', 'Dostepny'),
(5, 'K-005-1', 'Wypozyczony'),
(6, 'K-006-1', 'Dostepny'),
(7, 'K-007-1', 'Wypozyczony'),
(8, 'K-008-1', 'Dostepny'),
(8, 'K-008-2', 'Wycofany'),
(9, 'C-009-1', 'Dostepny'),
(10, 'C-010-1', 'Wypozyczony'),
(10, 'C-010-2', 'Dostepny'),
(11, 'C-011-1', 'Dostepny'),
(12, 'A-012-1', 'Dostepny'),
(13, 'A-013-1', 'Wypozyczony'),
(14, 'A-014-1', 'Dostepny');

INSERT INTO Czytelnicy (Imie, Nazwisko, Numer_Karty, Email, Telefon, Data_Waznosci_Karty) VALUES
('Anna', 'Kowalska', 'KC-0001', 'anna.kowalska@poczta.pl', '501234567', '2027-09-30'),
('Piotr', 'Nowak', 'KC-0002', 'p.nowak@poczta.pl', '602345678', '2027-03-31'),
('Katarzyna', 'Wiśniewska', 'KC-0003', 'kasia.w@poczta.pl', '703456789', '2027-06-30'),
('Tomasz', 'Wójcik', 'KC-0004', NULL, '504567890', '2026-10-31'),
('Magdalena', 'Kamińska', 'KC-0005', 'magda.kaminska@poczta.pl', NULL, '2027-12-31'),
('Michał', 'Lewandowski', 'KC-0006', 'm.lewandowski@poczta.pl', '606789012', '2027-01-31'),
('Agnieszka', 'Zielińska', 'KC-0007', 'aga.zielinska@poczta.pl', '507890123', '2027-08-31'),
('Jakub', 'Szymański', 'KC-0008', NULL, '608901234', '2027-05-31');

INSERT INTO Wypozyczenia (Id_Egzemplarza, Id_Czytelnika, Data_Wypozyczenia, Termin_Zwrotu, Data_Zwrotu) VALUES
(1, 1, '2026-09-01', '2026-10-01', '2026-09-25'),
(3, 2, '2026-09-10', '2026-10-10', '2026-10-20'),
(13, 3, '2026-10-01', '2026-10-15', '2026-11-20'),
(17, 5, '2026-10-05', '2026-10-26', '2026-10-30'),
(9, 1, '2026-10-12', '2026-11-11', '2026-11-08'),
(2, 6, '2026-11-20', '2026-12-20', NULL),
(5, 2, '2026-10-20', '2026-11-19', NULL),
(14, 7, '2026-12-01', '2026-12-15', NULL),
(18, 8, '2026-11-10', '2026-12-01', NULL),
(6, 1, '2026-12-05', '2027-01-04', NULL),
(10, 4, '2026-09-15', '2026-10-15', NULL),
(8, 5, '2026-12-10', '2027-01-09', NULL);

INSERT INTO Rezerwacje (Id_Pozycji, Id_Czytelnika, Data_Rezerwacji, Status) VALUES
(3, 3, '2026-11-25', 'Aktywna'),
(13, 6, '2026-12-02', 'Aktywna'),
(6, 1, '2026-10-08', 'Zrealizowana'),
(7, 7, '2026-10-20', 'Anulowana');

INSERT INTO Kary (Id_Wypozyczenia, Kwota, Data_Naliczenia, Czy_Zaplacona, Data_Zaplaty) VALUES
(2, 5.00, '2026-10-20', 1, '2026-10-20'),
(3, 10.00, '2026-11-20', 0, NULL),
(4, 4.00, '2026-10-30', 1, '2026-11-02');
