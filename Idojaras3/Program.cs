// deklaralas + inicializalas
int n;
Nap[] napok;

// beolvasas
beolvasas();

// feldolgozas
// kiiratas

void beolvasas()
{
    n = int.Parse(Console.ReadLine()!);
    napok = new Nap[n];

    for (int i = 0; i < n; i++)
    {
        string[] adatreszek = Console.ReadLine()!.Split();
        int high = int.Parse(adatreszek[0]);
        int low = int.Parse(adatreszek[1]);
        napok[i] = new Nap(low, high);
    }
}

void feldolgozas()
{
    
}

readonly record struct Nap
{
    public int High { get; init; }
    public int Low { get; init; }

    public Nap(int low, int high)
    {
        Low = low;
        High = high;
    }
}