using System;
using System.Collections.Generic;
using System.IO;
using BiuroPodrozy.Models;

namespace BiuroPodrozy.Services
{
    public static class RezerwacjaService
    {
        private static string sciezka = "dane/rezerwacje.txt";

  
        public static void DodajRezerwacje()
        {
            Console.Clear();
            Console.WriteLine("=== Dodawanie rezerwacji ===");

            Console.Write("Imię klienta: ");
            string imie = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(imie))
            {
                Console.WriteLine("Nie podano imienia!");
                Console.ReadKey();
                return;
            }

            Console.Write("Nazwisko klienta: ");
            string nazwisko = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nazwisko))
            {
                Console.WriteLine("Nie podano nazwiska!");
                Console.ReadKey();
                return;
            }

            int idKlienta = PobierzNoweIdKlienta();
            Klient klient = new Klient(idKlienta, imie, nazwisko);

         
            OfertaService.WyswietlOferty();
            Console.Write("Podaj ID oferty do rezerwacji: ");
            string idOferty = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(idOferty))
            {
                Console.WriteLine("Nie podano ID oferty!");
                Console.ReadKey();
                return;
            }

            Oferta oferta = OfertaService.PobierzOfertePoId(idOferty);
            if (oferta == null)
            {
                Console.WriteLine("Nie znaleziono oferty o podanym ID!");
                Console.ReadKey();
                return;
            }

          
            int idRezerwacji = PobierzNoweId();

            string rekord = $"{idRezerwacji};{klient.IdKlienta};{klient.Imie} {klient.Nazwisko};{oferta.Nazwa};{oferta.Id};Nieopłacona";

    
            string folder = Path.GetDirectoryName(sciezka);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            File.AppendAllText(sciezka, rekord + Environment.NewLine);

            Console.WriteLine("Rezerwacja dodana!");

           

            Console.ReadKey();
        }

     
        public static void WyswietlRezerwacje()
        {
            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Brak rezerwacji.");
                Console.ReadKey();
                return;
            }

            foreach (var linia in File.ReadAllLines(sciezka))
            {
                if (string.IsNullOrWhiteSpace(linia)) continue;

                var d = linia.Split(';');
                if (d.Length < 5) continue;

                Console.WriteLine(
                    $"ID: {d[0]} | Klient ID: {d[1]} | Imię i nazwisko: {d[2]} | Nazwa: {d[3]} | Oferta ID: {d[4]} | Status: {d[5]}"
                );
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
                var dane = l.Split(';');
                if (dane.Length < 1) continue;
                if (int.TryParse(dane[0], out int id) && id > maxId) maxId = id;
            }

            return maxId + 1;
        }

        private static int PobierzNoweIdKlienta()
        {
            if (!File.Exists(sciezka)) return 1;

            var linie = File.ReadAllLines(sciezka);
            int maxId = 0;

            foreach (var l in linie)
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var dane = l.Split(';');
                if (dane.Length < 2) continue;

            
                if (int.TryParse(dane[1], out int id))
                {
                    if (id > maxId) maxId = id;
                }
            }

            return maxId + 1;
        }

        public static void OznaczJakoOplacona(string idRezerwacji)
        {
            if (!File.Exists(sciezka))
                return;

            var linie = new List<string>(File.ReadAllLines(sciezka));

            for (int i = 0; i < linie.Count; i++)
            {
                if (linie[i].StartsWith(idRezerwacji + ";"))
                {
                    var d = linie[i].Split(';');
                    d[5] = "Opłacona";
                    linie[i] = string.Join(";", d);
                }
            }

            File.WriteAllLines(sciezka, linie);
        }
        public static (int klientId, int ofertaId)? PobierzDaneRezerwacji(int idRezerwacji)
        {
            if (!File.Exists(sciezka)) return null;

            foreach (var l in File.ReadAllLines(sciezka))
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var d = l.Split(';');
                if (int.Parse(d[0]) == idRezerwacji)
                    return (int.Parse(d[1]), int.Parse(d[2]));
            }
            return null;
        }
    }
}


