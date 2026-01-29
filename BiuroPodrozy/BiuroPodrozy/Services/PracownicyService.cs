using BiuroPodrozy.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace BiuroPodrozy.Services
{
    public static class PracownicyService
    {
        private static string sciezka = "dane/pracownicy.txt";

   
        public static void DodajPracownika()
        {
            Console.Clear();
            Console.WriteLine("=== Dodawanie nowego pracownika ===");

            Console.Write("Imię: ");
            string imie = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(imie))
            {
                Console.WriteLine("Nie podano imienia!");
                Console.ReadKey();
                return;
            }

            Console.Write("Nazwisko: ");
            string nazwisko = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nazwisko))
            {
                Console.WriteLine("Nie podano nazwiska!");
                Console.ReadKey();
                return;
            }

            Console.Write("Stanowisko: ");
            string stanowisko = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(stanowisko))
            {
                Console.WriteLine("Nie podano stanowiska!");
                Console.ReadKey();
                return;
            }

            int id = PobierzNoweId();

            Pracownik pracownik = new Pracownik(id, imie, nazwisko, stanowisko);

            Directory.CreateDirectory("dane");
            string rekord = $"{pracownik.Id};{pracownik.Imie};{pracownik.Nazwisko};{pracownik.Stanowisko}";
            File.AppendAllText(sciezka, rekord + Environment.NewLine);

            Console.WriteLine("Pracownik dodany!");
            Console.ReadKey();
        }

        public static void WyswietlPracownikow()
        {
            Console.Clear();
            Console.WriteLine("=== Lista pracowników ===");

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Brak pracowników.");
                Console.ReadKey();
                return;
            }

            var linie = File.ReadAllLines(sciezka);
            if (linie.Length == 0)
            {
                Console.WriteLine("Brak pracowników.");
                Console.ReadKey();
                return;
            }

            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;

                var d = l.Split(';');
                if (d.Length < 4) continue;

                Pracownik p = new Pracownik(int.Parse(d[0]), d[1], d[2], d[3]);
                Console.WriteLine($"ID: {p.Id} | {p}");
            }

            Console.ReadKey();
        }

        public static void EdytujPracownika()
        {
            WyswietlPracownikow();
            Console.Write("Podaj ID pracownika do edycji: ");
           
            string id = Console.ReadLine()?.Trim();

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Plik z pracownikami nie istnieje.");
                Console.ReadKey();
                return;
            }

            var linie = new List<string>(File.ReadAllLines(sciezka));
            bool znaleziono = false;

            for (int i = 0; i < linie.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(linie[i])) continue;
                var d = linie[i].Split(';');
                if (d[0] != id) continue;

                Console.Write("Nowe imię (pozostaw puste, aby nie zmieniać): ");
                string noweImie = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(noweImie)) d[1] = noweImie;

                Console.Write("Nowe nazwisko (pozostaw puste, aby nie zmieniać): ");
                string noweNazwisko = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(noweNazwisko)) d[2] = noweNazwisko;

                Console.Write("Nowe stanowisko (pozostaw puste, aby nie zmieniać): ");
                string noweStanowisko = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(noweStanowisko)) d[3] = noweStanowisko;

                linie[i] = string.Join(";", d);
                znaleziono = true;
                break;
            }

            if (znaleziono)
            {
                File.WriteAllLines(sciezka, linie);
                Console.WriteLine("Pracownik zaktualizowany!");
            }
            else
            {
                Console.WriteLine("Nie znaleziono pracownika o podanym ID.");
            }

            Console.ReadKey();
        }

      
        public static void UsunPracownika()
        {
            WyswietlPracownikow();
            Console.Write("Podaj ID pracownika do usunięcia: ");
            string id = Console.ReadLine()?.Trim();

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Plik z pracownikami nie istnieje.");
                Console.ReadKey();
                return;
            }

            var linie = new List<string>(File.ReadAllLines(sciezka));
            int usunieto = linie.RemoveAll(l => !string.IsNullOrWhiteSpace(l) && l.Split(';')[0] == id);

            if (usunieto > 0)
            {
                File.WriteAllLines(sciezka, linie);
                Console.WriteLine("Pracownik usunięty.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono pracownika o podanym ID.");
            }

            Console.ReadKey();
        }

    
        private static int PobierzNoweId()
        {
            if (!File.Exists(sciezka)) return 1;

            var linie = File.ReadAllLines(sciezka);
            int maxId = 0;

            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var d = l.Split(';');
                if (int.TryParse(d[0], out int id))
                    if (id > maxId) maxId = id;
            }

            return maxId + 1;
        }
    }
}
