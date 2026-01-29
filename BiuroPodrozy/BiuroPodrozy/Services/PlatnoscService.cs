using BiuroPodrozy.Models;
using BiuroPodrozy.Services;
using System;
using System.Collections.Generic;
using System.IO;


namespace BiuroPodrozy.Services
{
    public static class PlatnoscService
    {
        private static string sciezka = "dane/platnosci.txt";

        public static void DodajPlatnosc()
        {
            Console.Clear();
            Console.WriteLine("=== Dodawanie płatności ===");

            Console.Write("ID rezerwacji: ");
            string idRezerwacji = Console.ReadLine()?.Trim();

          
            var rezerwacje = File.Exists("dane/rezerwacje.txt") ? File.ReadAllLines("dane/rezerwacje.txt") : new string[0];
            string liniaRezerwacji = null;
            foreach (var l in rezerwacje)
            {
                var d = l.Split(';');
                if (d.Length >= 6 && d[0] == idRezerwacji)
                {
                    liniaRezerwacji = l;
                    break;
                }
            }

            if (liniaRezerwacji == null)
            {
                Console.WriteLine("Nie istnieje rezerwacja o podanym ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Kwota: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal kwota))
            {
                Console.WriteLine("Niepoprawna kwota!");
                Console.ReadKey();
                return;
            }

          
            int idPlatnosci = PobierzNoweId();
            Platnosc platnosc = new Platnosc(idPlatnosci, kwota);
            platnosc.Status = "Opłacona"; 

           
            string folder = Path.GetDirectoryName(sciezka);
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            
            string rekord = $"{platnosc.Id};{idRezerwacji};{platnosc.Kwota};{platnosc.Data:yyyy-MM-dd};{platnosc.Status}";
            File.AppendAllText(sciezka, rekord + Environment.NewLine);

           
            RezerwacjaService.OznaczJakoOplacona(idRezerwacji);

         
            var dane = liniaRezerwacji.Split(';');
            int klientId = int.Parse(dane[1]);     
            int ofertaId = int.Parse(dane[4]);     

            BiletService.UtworzBilet(int.Parse(idRezerwacji));

            Console.WriteLine("Płatność zapisana. Rezerwacja oznaczona jako opłacona, bilet dodany!");
            Console.ReadKey();
        }


        public static void WyswietlPlatnosci()
        {
            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Brak płatności.");
                Console.ReadKey();
                return;
            }

            var linie = File.ReadAllLines(sciezka);
            if (linie.Length == 0)
            {
                Console.WriteLine("Brak płatności.");
                Console.ReadKey();
                return;
            }

            foreach (var linia in linie)
            {
                if (string.IsNullOrWhiteSpace(linia)) continue;

                var d = linia.Split(';');
                if (d.Length < 5) continue; 

                Console.WriteLine(
                    $"ID: {d[0]} | Rezerwacja: {d[1]} | Kwota: {d[2]} zł | Data: {d[3]} | Status: {d[4]}"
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
                var d = l.Split(';');
                if (d.Length < 1) continue; 
                if (int.TryParse(d[0], out int id))
                {
                    if (id > maxId) maxId = id;
                }
            }

            return maxId + 1;
        }

    }
}

