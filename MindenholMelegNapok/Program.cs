// deklaralas
int n;
int m;
int[,] ej;
int szamossag;
List<int> napsorszamok;
// beolvasas
// Beolvasas();
// feldolgozas
// Feldolgozas();
// kiiratas
// KiIratas();

void Beolvasas()
{
    if (Console.IsInputRedirected)
    {
        ProgEnvBeolvasas();
    }
    else
    {
        KeziBeolvasas();
    }
}

void ProgEnvBeolvasas()
{
    string[] sor = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    n = int.Parse(sor[0]);
    m = int.Parse(sor[1]);

    ej = new int[n, m];
    for (int i = 0; i < n; i++)
    {
        sor = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int j = 0; j < m; j++)
        {
            ej[i, j] = int.Parse(sor[j]);
        }
    }
}

void KeziBeolvasas()
{
    Console.WriteLine("Üdvözöllek a \"Mindenhol meleg napok\" programban!");
    Console.WriteLine("A program megadja, mely napokon várható minden településen 0 foknál melegebb.");
    Console.WriteLine();

    n = EgeszBekeres("Add meg a települések számát (1-1000): ", 1, 1000);
    m = EgeszBekeres("Add meg a napok számát (1-1000): ", 1, 1000);

    ej = new int[n, m];
    for (int i = 0; i < n; i++)
    {
        Console.WriteLine();
        Console.WriteLine($"{i + 1}. település előrejelzett legmagasabb hőmérsékletei:");
        for (int j = 0; j < m; j++)
        {
            ej[i, j] = EgeszBekeres($"  {j + 1}. nap (-50 és 50 között): ", -50, 50);
        }
    }

    Console.WriteLine();
    Console.WriteLine("Köszönöm, minden adatot sikeresen beolvastam.");
}

int EgeszBekeres(string uzenet, int also, int felso)
{
    while (true)
    {
        Console.Write(uzenet);
        if (!int.TryParse(Console.ReadLine(), out int ertek))
        {
            Console.WriteLine("Hibás adat: egész számot adj meg! Próbáld újra.");
        }
        else if (ertek < also || ertek > felso)
        {
            Console.WriteLine($"Hibás adat: a számnak {also} és {felso} között kell lennie! Próbáld újra.");
        }
        else
        {
            return ertek;
        }
    }
}

bool fagyfelett(int i)
{
    int j;
    bool fagyfelett;

    j = 1;
    while ((j <= n) && (ej[j-1,i-1] > 0))
    {
        j = j+1;
    }

    fagyfelett = (j > n);

    return fagyfelett;
}

void Feldolgozas()
{
    int i;

    napsorszamok = new List<int>();
    for (i = 1; i < m; i++)
    {
        if (fagyfelett(i))
        {
            napsorszamok.Add(i);
        }
    }
    szamossag = napsorszamok.Count;
}

void KiIratas()
{
    if (Console.IsInputRedirected)
    {
        ProgEnvKiIratas();
    }
    else
    {
        KeziKiIratas();
    }
}

void ProgEnvKiIratas()
{
    Console.Write(szamossag);
    foreach (int nap in napsorszamok)
    {
        Console.Write($" {nap}");
    }
    Console.WriteLine();
}

void KeziKiIratas()
{
    Console.WriteLine();
    if (szamossag == 0)
    {
        Console.WriteLine("Sajnos nincs olyan nap, amikor mindenhol 0 foknál melegebb várható.");
    }
    else
    {
        Console.WriteLine($"Összesen {szamossag} napon várható mindenhol 0 foknál melegebb.");
        Console.WriteLine($"Ezek a következők: {string.Join(", ", napsorszamok.Select(nap => $"{nap}. nap"))}.");
    }
}