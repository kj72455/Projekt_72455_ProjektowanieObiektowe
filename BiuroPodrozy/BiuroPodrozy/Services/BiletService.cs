using BiuroPodrozy.Models;
using System;
using System.IO;



namespace BiuroPodrozy.Services
{
    public static class BiletService
    {
        private static string sciezka = "dane/bilety.txt";
        private static string rezerwacje = "dane/rezerwacje.txt";

 
        public static void UtworzBilet(int rezerwacjaId)
        {
       
            var rezerwacja = PobierzRezerwacjePoId(rezerwacjaId);
            if (rezerwacja == null || rezerwacja.Status != "Opłacona")
                return; 

            int id = PobierzNoweId();

            
            string rekord = $"{id};{rezerwacja.Id};{rezerwacja.ImieKlienta};{rezerwacja.NazwiskoKlienta};{rezerwacja.OfertaId};{DateTime.Now:yyyy-MM-dd}";

            Directory.CreateDirectory("dane");
            File.AppendAllText(sciezka, rekord + Environment.NewLine);
        }

        private static int PobierzNoweId()
        {
            if (!File.Exists(sciezka)) return 1;

            var linie = File.ReadAllLines(sciezka);
            for (int i = linie.Length - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(linie[i])) continue;

                var d = linie[i].Split(';');
                if (int.TryParse(d[0], out int id))
                    return id + 1;
            }
            return 1;
        }

    
        public static void WyswietlAktywneBilety()
        {
            Console.Clear();
            Console.WriteLine("=== AKTYWNE BILETY ===");

            if (!File.Exists(sciezka))
            {
                Console.WriteLine("Brak biletów.");
                Console.ReadKey();
                return;
            }

            foreach (var l in File.ReadAllLines(sciezka))
            {
                if (string.IsNullOrWhiteSpace(l)) continue;

                var d = l.Split(';');
                if (d.Length < 6) continue;

                Console.WriteLine(
                    $"Bilet ID: {d[0]} | Klient: {d[2]} | Status: {d[3]} | Oferta ID: {d[4]} | Data: {d[5]}"
                );
            }

            Console.ReadKey();
        }

     
        private static Rezerwacja PobierzRezerwacjePoId(int rezerwacjaId)
        {
            if (!File.Exists(rezerwacje)) return null;

            foreach (var l in File.ReadAllLines(rezerwacje))
            {
                if (string.IsNullOrWhiteSpace(l)) continue;

                var d = l.Split(';');
                if (d.Length < 5) continue;

                if (int.TryParse(d[0], out int id) && id == rezerwacjaId)
                {
                    return new Rezerwacja
                    {
                        Id = id,
                        ImieKlienta = d[2],
                        NazwiskoKlienta = d[3],
                        OfertaId = int.Parse(d[4]),
                        Status = d[5]
                    };
                }
            }
            return null;
        }
    }


    internal class Rezerwacja
    {
        public int Id { get; set; }
        public string ImieKlienta { get; set; }
        public string NazwiskoKlienta { get; set; }
        public int OfertaId { get; set; }
        public string Status { get; set; }
    }
}
