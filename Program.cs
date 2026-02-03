using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KalkulatorWydatkow
{
    // Klasa reprezentująca pojedynczy wydatek
    class Wydatek
    {
        public string Nazwa { get; set; }
        public decimal Kwota { get; set; }

        public Wydatek(string nazwa, decimal kwota)
        {
            Nazwa = nazwa;
            Kwota = kwota;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Wydatek> listaWydatkow = new List<Wydatek>();
            bool dzialaj = true;

            while (dzialaj)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Dodaj wydatek");
                Console.WriteLine("2. Wyświetl listę wydatków");
                Console.WriteLine("3. Oblicz łączną kwotę wydatków");
                Console.WriteLine("4. Znajdź największy wydatek");
                Console.WriteLine("5. Wyjdź");
                Console.Write("Wybierz opcję: ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        DodajWydatek(listaWydatkow);
                        break;
                    case "2":
                        WyswietlWydatki(listaWydatkow);
                        break;
                    case "3":
                        ObliczSume(listaWydatkow);
                        break;
                    case "4":
                        ZnajdzNajwiekszy(listaWydatkow);
                        break;
                    case "5":
                        dzialaj = false;
                        Console.WriteLine("Zamykanie programu...");
                        break;
                    default:
                        Console.WriteLine("Nieprawidłowa opcja. Spróbuj ponownie.");
                        break;
                }
            }
        }

        static void DodajWydatek(List<Wydatek> lista)
        {
            Console.Write("Podaj nazwę wydatku: ");
            string nazwa = Console.ReadLine();

            Console.Write("Podaj kwotę wydatku: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal kwota) && kwota >= 0)
            {
                lista.Add(new Wydatek(nazwa, kwota));
                Console.WriteLine("Dodano pomyślnie.");
            }
            else
            {
                Console.WriteLine("Błąd: Nieprawidłowa kwota.");
            }
        }

        static void WyswietlWydatki(List<Wydatek> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("Lista wydatków jest pusta.");
                return;
            }

            Console.WriteLine("\nLista wydatków:");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {lista[i].Nazwa} - {lista[i].Kwota:C}");
            }
        }

        static void ObliczSume(List<Wydatek> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("Brak wydatków do zsumowania.");
                return;
            }

            decimal suma = lista.Sum(w => w.Kwota);
            Console.WriteLine($"Łączna kwota wydatków: {suma:C}");
        }

        static void ZnajdzNajwiekszy(List<Wydatek> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("Lista jest pusta.");
                return;
            }

            var najwiekszy = lista.OrderByDescending(w => w.Kwota).First();
            Console.WriteLine($"Największy wydatek: {najwiekszy.Nazwa} - {najwiekszy.Kwota:C}");
        }
    }
}