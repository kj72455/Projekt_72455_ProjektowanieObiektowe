using System;
using System.Collections.Generic;
using System.IO;
using BiuroPodrozy.Models;

namespace BiuroPodrozy.Services
{
    public static class OfertaService
    {
        private static string sciezka = "dane/oferty.txt";

       
        public static void DodajOferte()
        {
            Console.Clear();
            Console.WriteLine("=== Dodawanie nowej wycieczki ===");

            Console.Write("Nazwa wycieczki: ");
            string nazwa = Console.ReadLine();

            Console.Write("Cena (PLN): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cena))
            {
                Console.WriteLine("Nieprawidłowa cena!");
                Console.ReadKey();
                return;
            }

            Console.Write("Kraj: ");
            string kraj = Console.ReadLine();

            Console.Write("Data wyjazdu (rrrr-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataWyjazdu))
            {
                Console.WriteLine("Nieprawidłowa data wyjazdu!");
                Console.ReadKey();
                return;
            }

            Console.Write("Data powrotu (rrrr-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataPowrotu))
            {
                Console.WriteLine("Nieprawidłowa data powrotu!");
                Console.ReadKey();
                return;
            }

            int id = PobierzNoweId();

            Wycieczka wycieczka = new Wycieczka(id, nazwa, cena, true, kraj, dataWyjazdu, dataPowrotu);

            string folder = Path.GetDirectoryName(sciezka);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string rekord = $"{wycieczka.Id};{wycieczka.Nazwa};{wycieczka.Cena};{wycieczka.Kraj};{wycieczka.DataWyjazdu:yyyy-MM-dd};{wycieczka.DataPowrotu:yyyy-MM-dd}";

            File.AppendAllText(sciezka, rekord + Environment.NewLine);
            Console.WriteLine("Wycieczka dodana pomyślnie!");
            Console.ReadKey();
        }

      
        public static void WyswietlOferty()
        {
            Console.Clear();
            Console.WriteLine("=== Lista wycieczek ===");

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Plik z ofertami nie istnieje.");
                Console.ReadKey();
                return;
            }

            var linie = File.ReadAllLines(sciezka);
            if (linie.Length == 0)
            {
                Console.WriteLine("Brak ofert do wyświetlenia.");
                Console.ReadKey();
                return;
            }

            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var dane = l.Split(';');
                if (dane.Length < 6) continue;

                int id = int.Parse(dane[0]);
                string nazwa = dane[1];
                decimal cena = decimal.Parse(dane[2]);
                string kraj = dane[3];
                DateTime wyjazd = DateTime.Parse(dane[4]);
                DateTime powrot = DateTime.Parse(dane[5]);

                Wycieczka w = new Wycieczka(id, nazwa, cena, true, kraj, wyjazd, powrot);

                Console.WriteLine($"ID: {w.Id} | {w.Nazwa} | Cena: {w.Cena} zł | Kraj: {w.Kraj} | Wyjazd: {w.DataWyjazdu:yyyy-MM-dd} | Powrót: {w.DataPowrotu:yyyy-MM-dd}");
            }

            Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować...");
            Console.ReadKey();
        }

       
        public static void EdytujOferte()
        {
            Console.Clear();
            Console.WriteLine("=== Edycja wycieczki ===");

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Plik z ofertami nie istnieje.");
                Console.ReadKey();
                return;
            }

            var linie = File.ReadAllLines(sciezka);
            if (linie.Length == 0)
            {
                Console.WriteLine("Brak ofert do edycji.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Dostępne wycieczki:");
            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var dane = l.Split(';');
                if (dane.Length < 6) continue;
                Console.WriteLine($"{dane[0]}. {dane[1]} - {dane[2]} PLN | {dane[3]} | {dane[4]} do {dane[5]}");
            }

            Console.Write("Podaj ID wycieczki do edycji: ");
            string szukaneId = Console.ReadLine();

            bool znaleziono = false;

            for (int i = 0; i < linie.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linie[i])) continue;
                var dane = linie[i].Split(';');
                if (dane.Length < 6) continue;

                if (dane[0] == szukaneId)
                {
                    Console.Write("Nowa nazwa: ");
                    string nowaNazwa = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nowaNazwa)) dane[1] = nowaNazwa;

                    Console.Write("Nowa cena: ");
                    string nowaCena = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nowaCena)) dane[2] = nowaCena;

                    Console.Write("Nowy kraj: ");
                    string nowyKraj = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nowyKraj)) dane[3] = nowyKraj;

                    Console.Write("Nowa data wyjazdu (rrrr-mm-dd): ");
                    string nowyWyjazd = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nowyWyjazd)) dane[4] = nowyWyjazd;

                    Console.Write("Nowa data powrotu (rrrr-mm-dd): ");
                    string nowyPowrot = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nowyPowrot)) dane[5] = nowyPowrot;

                    linie[i] = string.Join(";", dane);
                    znaleziono = true;
                    Console.WriteLine("Pomyślnie edytowano wycieczkę!");
                    break;
                }
            }

            if (!znaleziono) Console.WriteLine("Nie znaleziono wycieczki o podanym ID.");
            else File.WriteAllLines(sciezka, linie);

            
            Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować...");
            Console.ReadKey();
        }

       
        public static void UsunOferte()
        {
            Console.Write("Podaj ID wycieczki do usunięcia: ");
            string id = Console.ReadLine();

            if (!File.Exists(sciezka)) return;

            var linie = new List<string>(File.ReadAllLines(sciezka));
            linie.RemoveAll(l => l.StartsWith(id + ";"));
            File.WriteAllLines(sciezka, linie);

            Console.WriteLine("Wycieczka usunięta (jeśli istniała).");
            Console.ReadKey();
        }

        private static int PobierzNoweId()
        {
            if (!File.Exists(sciezka)) return 1;

            var linie = File.ReadAllLines(sciezka);

         
            for (int i = linie.Length - 1; i >= 0; i--)
            {
                var linia = linie[i].Trim();
                if (string.IsNullOrWhiteSpace(linia)) continue; 

                var dane = linia.Split(';');
                if (dane.Length < 1) continue; 

                if (int.TryParse(dane[0], out int id))
                {
                    return id + 1; 
                }
            }

            return 1; 
        }
        public static Oferta PobierzOfertePoId(string szukaneId)
        {
            if (!File.Exists(sciezka))
                return null;

            var linie = File.ReadAllLines(sciezka);

            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;

                var dane = l.Split(';');
                if (dane.Length < 6) continue; 

                if (dane[0] == szukaneId)
                {
                    int id = int.Parse(dane[0]);
                    string nazwa = dane[1];
                    decimal cena = decimal.Parse(dane[2]);
                    string kraj = dane[3];
                    DateTime wyjazd = DateTime.Parse(dane[4]);
                    DateTime powrot = DateTime.Parse(dane[5]);

                    return new Wycieczka(id, nazwa, cena, true, kraj, wyjazd, powrot);
                }
            }

            return null;
        }
    }
}

