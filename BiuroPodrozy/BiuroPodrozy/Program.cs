using System;
using BiuroPodrozy.Services;
using BiuroPodrozy.Models;

namespace BiuroPodrozy
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BIURO PODRÓŻY ===");
                Console.WriteLine("1. Oferty (CRUD)");
                Console.WriteLine("2. Rezerwacje");
                Console.WriteLine("3. Płatności");
                Console.WriteLine("4. Zarządzaj pracownikami");
                Console.WriteLine("0. Wyjście");

                switch (Console.ReadLine())
                {
                    case "1":
                        MenuOfert();
                        break;
                    case "2":
                        MenuRezerwacji();
                        break;
                    case "3":
                        MenuPlatnosci();
                        break;
                    case "4":
                        MenuZarzadzajPracownikami();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Nieprawidłowy wybór, spróbuj ponownie.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void MenuZarzadzajPracownikami()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ZARZĄDZANIE PRACOWNIKAMI ===");
                Console.WriteLine("1. Dodaj pracownika");
                Console.WriteLine("2. Wyświetl pracowników");
                Console.WriteLine("3. Edytuj pracownika");
                Console.WriteLine("4. Usuń pracownika");
                Console.WriteLine("0. Powrót do menu głównego");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        PracownicyService.DodajPracownika();
                        break;
                    case "2":
                        PracownicyService.WyswietlPracownikow();
                        break;
                    case "3":
                        PracownicyService.EdytujPracownika();
                        break;
                    case "4":
                        PracownicyService.UsunPracownika();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Nieprawidłowy wybór.");
                        Console.ReadKey();
                        break;
                }
            }
        }

  
        static void MenuOfert()
        {
            Console.Clear();
            Console.WriteLine("=== Zarządzanie ofertami ===");
            Console.WriteLine("1. Wyświetl oferty");
            Console.WriteLine("2. Dodaj ofertę");
            Console.WriteLine("3. Edytuj ofertę");
            Console.WriteLine("4. Usuń ofertę");
            Console.WriteLine("0. Powrót");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    OfertaService.WyswietlOferty();
                    break;
                case "2":
                    OfertaService.DodajOferte();
                    break;
                case "3":
                    OfertaService.EdytujOferte();
                    break;
                case "4":
                    OfertaService.UsunOferte();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    Console.ReadKey();
                    break;
            }
        }


        static void MenuRezerwacji()
        {
            Console.Clear();
            Console.WriteLine("=== Rezerwacje ===");
            Console.WriteLine("1. Dodaj rezerwację");
            Console.WriteLine("2. Wyświetl rezerwacje");
            Console.WriteLine("3. Pokaż aktywne bilety");
            Console.WriteLine("0. Powrót");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    RezerwacjaService.DodajRezerwacje();
                    break;
                case "2":
                    RezerwacjaService.WyswietlRezerwacje();
                    break;
                case "3":
                    BiletService.WyswietlAktywneBilety();
                    break;

                case "0":
                    return;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    Console.ReadKey();
                    break;
            }
        }

  
        static void MenuPlatnosci()
        {
            Console.Clear();
            Console.WriteLine("=== Płatności ===");
            Console.WriteLine("1. Dodaj płatność");
            Console.WriteLine("2. Wyświetl płatności");
            Console.WriteLine("0. Powrót");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    PlatnoscService.DodajPlatnosc();
                    break;
                case "2":
                    PlatnoscService.WyswietlPlatnosci();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}


