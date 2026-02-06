using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // dwie listy na dane, po wylaczeniu programu wszystko znika
        List<string> nazwa_co = new List<string>();
        List<double> ile_kasy = new List<double>();

        while (true)
        {
            Console.WriteLine("\n--- CO TAM WYDALEŚ? ---");
            Console.WriteLine("1. Dodaj cos");
            Console.WriteLine("2. Pokaz wszystko");
            Console.WriteLine("3. Ile to razem?");
            Console.WriteLine("4. Najwiekszy wydatek");
            Console.WriteLine("5. Wyjdz stąd");
            Console.Write("Numer opcji: ");
            
            string opcja = Console.ReadLine();

            if (opcja == "1")
            {
                Console.Write("Na co to poszło? ");
                string n = Console.ReadLine();
                Console.Write("Ile kosztowało? ");
                // proste wczytywanie bez zabezpieczen
                double k = double.Parse(Console.ReadLine());

                nazwa_co.Add(n);
                ile_kasy.Add(k);
                Console.WriteLine("Dopisane do listy.");
            }
            else if (opcja == "2")
            {
                Console.WriteLine("Twoja lista:");
                for (int i = 0; i < nazwa_co.Count; i++)
                {
                    Console.WriteLine(nazwa_co[i] + " - " + ile_kasy[i] + " zl");
                }
            }
            else if (opcja == "3")
            {
                double suma = 0;
                foreach (double kasa in ile_kasy)
                {
                    suma += kasa;
                }
                Console.WriteLine("W sumie wydales: " + suma + " zl");
            }
            else if (opcja == "4")
            {
                if (ile_kasy.Count > 0)
                {
                    double max = 0;
                    int index = 0;
                    for (int i = 0; i < ile_kasy.Count; i++)
                    {
                        if (ile_kasy[i] > max)
                        {
                            max = ile_kasy[i];
                            index = i;
                        }
                    }
                    Console.WriteLine("Najdroższe było: " + nazwa_co[index] + " za " + max + " zl");
                }
                else { Console.WriteLine("Lista jest pusta!"); }
            }
            else if (opcja == "5")
            {
                break; // konczy petle i wychodzi
            }
        }
    }
}