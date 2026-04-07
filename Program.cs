using System;
using System.Collections.Generic;

class laby4
{
    // 1. Suma cyfr stringa
    public static int suma(string cyfra)
    {
        int suma = 0;
        foreach (char liczba in cyfra)
        {
            suma += liczba - '0';
        }
        return suma;
    }

    // 2. Największa liczba
    public static int najwieksza(int liczba1, int liczba2)
    {
        return (liczba1 > liczba2) ? liczba1 : liczba2;
    }

    // 3. Sprawdzenie Pitagorejskie
    public static bool pitagorejskie(int liczba1, int liczba2, int liczba3)
    {
        int max = Math.Max(liczba1, Math.Max(liczba2, liczba3));
        int x, y;

        if (max == liczba1) { x = liczba2; y = liczba3; }
        else if (max == liczba2) { x = liczba1; y = liczba3; }
        else { x = liczba1; y = liczba2; }

        return max * max == x * x + y * y;
    }

    // 5. Rekurencyjne potęgowanie
    public static int Potega(int a, int b)
    {
        if (b == 0) return 1;
        return a * Potega(a, b - 1);
    }

    // 6. Rekurencyjny Fibonacci
    public static int Fibonacci(int n)
    {
        if (n == 0) return 0;
        if (n == 1) return 1;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    // 7. Liczenie wystąpień łańcucha w stringu
    public static int strFindAndCount(string gdzie, string co)
    {
        int count = 0;
        int index = 0;
        while ((index = gdzie.IndexOf(co, index)) != -1)
        {
            count++;
            index += co.Length;
        }
        return count;
    }

    static void Main(string[] args)
    {
        // Zadanie 1: suma cyfr
        Console.WriteLine("Pora na sumę cyfr.");
        Console.Write("Podaj liczbę: ");
        string liczba = Console.ReadLine();
        Console.WriteLine("Suma cyfr: " + suma(liczba));

        // Zadanie 2: największa liczba
        Console.WriteLine("\nCzas na większą liczbę.");
        Console.Write("Podaj liczbę 1: ");
        int zmienna1 = int.Parse(Console.ReadLine());
        Console.Write("Podaj liczbę 2: ");
        int zmienna2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Większa liczba: " + najwieksza(zmienna1, zmienna2));

        // Zadanie 3: pitagorejskie
        Console.WriteLine("\nCzas na pitagorasa.");
        Console.Write("Podaj liczbe 1: ");
        zmienna1 = int.Parse(Console.ReadLine());
        Console.Write("Podaj liczbę 2: ");
        zmienna2 = int.Parse(Console.ReadLine());
        Console.Write("Podaj liczbę 3: ");
        int zmienna3 = int.Parse(Console.ReadLine());

        Console.WriteLine(pitagorejskie(zmienna1, zmienna2, zmienna3)
            ? "Podane liczby są pitagorejskie."
            : "Podane liczby nie są pitagorejskie.");

        // Wyświetlanie wszystkich pitagorejskich trojek do 10
        Console.WriteLine("\nPitagorejskie trojki od 1 do 10:");
        var unikatoweTrojki = new HashSet<string>();
        for (int i = 1; i < 11; i++)
        {
            for (int j = i; j < 11; j++)
            {
                for (int k = j; k < 11; k++)
                {
                    if (pitagorejskie(i, j, k))
                    {
                        string trojka = $"{i} {j} {k}";
                        if (!unikatoweTrojki.Contains(trojka))
                        {
                            unikatoweTrojki.Add(trojka);
                            Console.WriteLine(trojka);
                        }
                    }
                }
            }
        }

        // Zadanie 5: potęga rekurencyjna
        Console.WriteLine("\nRekurencyjne potęgowanie.");
        Console.Write("Podaj podstawę: ");
        int podstawa = int.Parse(Console.ReadLine());
        Console.Write("Podaj wykładnik: ");
        int wykladnik = int.Parse(Console.ReadLine());
        Console.WriteLine($"Wynik: {Potega(podstawa, wykladnik)}");

        // Zadanie 6: ciąg Fibonacciego
        Console.WriteLine("\nCiąg Fibonacciego.");
        Console.Write("Ile wyrazów chcesz zobaczyć? ");
        int ile = int.Parse(Console.ReadLine());
        for (int i = 0; i < ile; i++)
        {
            Console.Write(Fibonacci(i) + " ");
        }
        Console.WriteLine();

        // Zadanie 7: strFindAndCount
        Console.WriteLine("\nZliczanie wystąpień łańcucha.");
        Console.Write("Podaj tekst: ");
        string tekst = Console.ReadLine();
        Console.Write("Podaj szukany łańcuch: ");
        string szukany = Console.ReadLine();
        Console.WriteLine($"Wystąpień: {strFindAndCount(tekst, szukany)}");
    }
}