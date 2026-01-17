using System;
using System.Collections.Generic;
using System.Linq;

namespace Zadania_1_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== WYKONANIE WSZYSTKICH ZADAŃ 1-7 ===");
            Console.WriteLine();

            // ZADANIE 1: Pętla while - hasło
            Console.WriteLine("ZADANIE 1: Pętla while - sprawdzanie hasła");
            Zadanie1();
            Console.WriteLine();

            // ZADANIE 2: Pętla do...while - liczba dodatnia
            Console.WriteLine("ZADANIE 2: Pętla do...while - liczba dodatnia");
            Zadanie2();
            Console.WriteLine();

            // ZADANIE 3: Pętla foreach - miasta
            Console.WriteLine("ZADANIE 3: Pętla foreach - miasta");
            Zadanie3();
            Console.WriteLine();

            // ZADANIE 4: Klasa i obiekt - Osoba
            Console.WriteLine("ZADANIE 4: Klasa i obiekt");
            Zadanie4();
            Console.WriteLine();

            // ZADANIE 5: Enkapsulacja - KontoBankowe
            Console.WriteLine("ZADANIE 5: Enkapsulacja (hermetyzacja)");
            Zadanie5();
            Console.WriteLine();

            // ZADANIE 6: Dziedziczenie - Zwierzęta
            Console.WriteLine("ZADANIE 6: Dziedziczenie");
            Zadanie6();
            Console.WriteLine();

            // ZADANIE 7: Polimorfizm
            Console.WriteLine("ZADANIE 7: Polimorfizm");
            Zadanie7();
            Console.WriteLine();

            // DODATKOWY MINI PROJEKT: System biblioteki
            Console.WriteLine("=== MINI PROJEKT: SYSTEM BIBLIOTECZNY ===");
            MiniProjekt();

            Console.WriteLine("\n=== KONIEC PROGRAMU ===");
            Console.ReadKey();
        }

        // ===== ZADANIE 1: PĘTLA WHILE =====
        static void Zadanie1()
        {
            string poprawneHaslo = "admin123";
            string haslo;

            Console.Write("Podaj hasło (admin123): ");
            haslo = Console.ReadLine();

            // PĘTLA WHILE
            while (haslo != poprawneHaslo)
            {
                Console.Write("Błędne hasło. Spróbuj ponownie: ");
                haslo = Console.ReadLine();
            }

            Console.WriteLine("✅ Zalogowano pomyślnie!");
        }

        // ===== ZADANIE 2: PĘTLA DO...WHILE =====
        static void Zadanie2()
        {
            int liczba;

            // PĘTLA DO...WHILE
            do
            {
                Console.Write("Podaj liczbę większą od zera: ");
                liczba = Convert.ToInt32(Console.ReadLine());

                if (liczba <= 0)
                {
                    Console.WriteLine("❌ Liczba musi być większa od zera!");
                }
            }
            while (liczba <= 0);

            Console.WriteLine($"✅ Poprawna liczba: {liczba}");
        }

        // ===== ZADANIE 3: PĘTLA FOREACH =====
        static void Zadanie3()
        {
            // Tablica z miastami
            string[] miasta = { "Warszawa", "Kraków", "Gdańsk", "Wrocław", "Poznań" };

            Console.WriteLine("Lista miast:");

            // PĘTLA FOREACH
            foreach (string miasto in miasta)
            {
                Console.WriteLine($"  - {miasto}");
            }

            Console.WriteLine($"Łącznie miast: {miasta.Length}");
        }

        // ===== ZADANIE 4: KLASA I OBIEKT =====
        static void Zadanie4()
        {
            // Utwórz kilka osób
            Osoba osoba1 = new Osoba("Jan", 25);
            Osoba osoba2 = new Osoba("Anna", 30);
            Osoba osoba3 = new Osoba("Piotr", 35);

            // Wywołaj metodę PrzedstawSie()
            osoba1.PrzedstawSie();
            osoba2.PrzedstawSie();
            osoba3.PrzedstawSie();
        }

        // ===== ZADANIE 5: ENKAPSULACJA =====
        static void Zadanie5()
        {
            KontoBankowe konto = new KontoBankowe();

            konto.Wplata(1000);
            Console.WriteLine($"Saldo po wpłacie 1000: {konto.PobierzSaldo()} zł");

            konto.Wyplata(500);
            Console.WriteLine($"Saldo po wypłacie 500: {konto.PobierzSaldo()} zł");

            konto.Wyplata(600); // Próba wypłaty więcej niż na koncie
            Console.WriteLine($"Saldo końcowe: {konto.PobierzSaldo()} zł");
        }

        // ===== ZADANIE 6: DZIEDZICZENIE =====
        static void Zadanie6()
        {
            Pies pies = new Pies();
            Kot kot = new Kot();

            Console.WriteLine("Zwierzęta dziedziczące po klasie Zwierze:");

            pies.Jedz();
            pies.Szczekaj();

            kot.Jedz();
            kot.Miaucz();
        }

        // ===== ZADANIE 7: POLIMORFIZM =====
        static void Zadanie7()
        {
            // Tablica zwierząt (polimorfizm)
            ZwierzePolimorficzne[] zwierzeta = new ZwierzePolimorficzne[3];
            zwierzeta[0] = new PiesPolimorficzny();
            zwierzeta[1] = new KotPolimorficzny();
            zwierzeta[2] = new PiesPolimorficzny();

            Console.WriteLine("Zwierzęta wydają dźwięki (polimorfizm):");

            // PĘTLA FOREACH z polimorfizmem
            foreach (ZwierzePolimorficzne zwierze in zwierzeta)
            {
                zwierze.DajGlos();
            }
        }

        // ===== MINI PROJEKT: SYSTEM BIBLIOTECZNY =====
        static void MiniProjekt()
        {
            // Tworzenie pojazdów
            Samochod samochod = new Samochod("Toyota", 2020);
            ElektrycznySamochod tesla = new ElektrycznySamochod("Tesla", 2023, 85);

            // Testowanie funkcjonalności
            samochod.Start();
            samochod.Jedz();
            Console.WriteLine($"Marka: {samochod.Marka}, Rok: {samochod.RokProdukcji}");

            tesla.Start();
            tesla.Jedz();
            tesla.Laduj();
            Console.WriteLine($"Marka: {tesla.Marka}, Rok: {tesla.RokProdukcji}, Bateria: {tesla.PojemnoscBaterii} kWh");

            // Tablica pojazdów z polimorfizmem
            Pojazd[] pojazdy = new Pojazd[2];
            pojazdy[0] = samochod;
            pojazdy[1] = tesla;

            Console.WriteLine("\nWszystkie pojazdy:");
            foreach (Pojazd p in pojazdy)
            {
                p.Start(); // Polimorfizm - różne implementacje
            }
        }
    }

    // ===== KLASY DLA ZADAŃ =====

    // ZADANIE 4: KLASA OSOBA
    class Osoba
    {
        public string Imie;
        public int Wiek;

        public Osoba(string imie, int wiek)
        {
            Imie = imie;
            Wiek = wiek;
        }

        public void PrzedstawSie()
        {
            Console.WriteLine($"Cześć, jestem {Imie} i mam {Wiek} lat.");
        }
    }

    // ZADANIE 5: KONTO BANKOWE (ENKAPSULACJA)
    class KontoBankowe
    {
        private double saldo = 0;

        public void Wplata(double kwota)
        {
            if (kwota > 0)
            {
                saldo += kwota;
                Console.WriteLine($"✅ Wpłacono {kwota} zł");
            }
        }

        public void Wyplata(double kwota)
        {
            if (kwota > 0)
            {
                if (kwota <= saldo)
                {
                    saldo -= kwota;
                    Console.WriteLine($"✅ Wypłacono {kwota} zł");
                }
                else
                {
                    Console.WriteLine($"❌ Brak środków! Saldo: {saldo} zł, próba wypłaty: {kwota} zł");
                }
            }
        }

        public double PobierzSaldo()
        {
            return saldo;
        }
    }

    // ZADANIE 6: DZIEDZICZENIE
    class Zwierze
    {
        public void Jedz()
        {
            Console.WriteLine("Zwierzę je...");
        }
    }

    class Pies : Zwierze
    {
        public void Szczekaj()
        {
            Console.WriteLine("Hau hau!");
        }
    }

    class Kot : Zwierze
    {
        public void Miaucz()
        {
            Console.WriteLine("Miau!");
        }
    }

    // ZADANIE 7: POLIMORFIZM
    class ZwierzePolimorficzne
    {
        public virtual void DajGlos()
        {
            Console.WriteLine("Zwierzę wydaje dźwięk");
        }
    }

    class PiesPolimorficzny : ZwierzePolimorficzne
    {
        public override void DajGlos()
        {
            Console.WriteLine("Hau hau! (pies)");
        }
    }

    class KotPolimorficzny : ZwierzePolimorficzne
    {
        public override void DajGlos()
        {
            Console.WriteLine("Miau! (kot)");
        }
    }

    // MINI PROJEKT: SYSTEM POJAZDÓW
    class Pojazd
    {
        public string Marka;
        public int RokProdukcji;

        public Pojazd(string marka, int rok)
        {
            Marka = marka;
            RokProdukcji = rok;
        }

        public virtual void Start()
        {
            Console.WriteLine($"{Marka} uruchomiony");
        }
    }

    class Samochod : Pojazd
    {
        public Samochod(string marka, int rok) : base(marka, rok) { }

        public void Jedz()
        {
            Console.WriteLine($"{Marka} jedzie!");
        }

        public override void Start()
        {
            base.Start();
            Console.WriteLine("Silnik spalinowy uruchomiony");
        }
    }

    class ElektrycznySamochod : Samochod
    {
        public int PojemnoscBaterii;

        public ElektrycznySamochod(string marka, int rok, int bateria)
            : base(marka, rok)
        {
            PojemnoscBaterii = bateria;
        }

        public void Laduj()
        {
            Console.WriteLine($"{Marka} ładuje baterię {PojemnoscBaterii} kWh...");
        }

        public override void Start()
        {
            Console.WriteLine($"{Marka} uruchomiony (elektryczny)");
            Console.WriteLine("Silnik elektryczny gotowy");
        }
    }
}
