// deklaralas
int n;
int s;
int[] tomb;

// beolvasas
beolvas();

// feldolgozas
feldolgozas();

// kiiras
kiiras();

int szamol(int i)
{
    int db = 0;
    for (int j = i+1; j <= n; j++)
    {
        if (tomb[j-1] < tomb[i-1])
        {
            db++;
        }
    }
    return db;
}

void beolvas()
{
    n = int.Parse(Console.ReadLine());

    tomb = new int[n];

    for (int i = 0; i < n; i++)
    {
        tomb[i] = int.Parse(Console.ReadLine());
    }
}

void feldolgozas()
{
    s = 0;
    for (int i = 1; i <= n-1; i++)
    {
        s = s + szamol(i);
    }
}

void kiiras()
{
    Console.WriteLine(s);
}