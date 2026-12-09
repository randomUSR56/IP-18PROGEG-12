int n, gysz, szfsz;
cukor[] cukrok;
beolvasas();

void feladat1()
{
    int minind = 0;
    int minért = cukrok[0].ar;
    for (int i = 1; i < n; i++)
    {
        if (minért > cukrok[i].ar)
        {
            minért = cukrok[i].ar;
            minind = i;
        }
    }
    Console.WriteLine(cukrok[minind].gyarto + " " + cukrok[minind].fajta);
}

void feladat2()
{
    int maxind = 1;
    int maxért = megszamol(1);
    for (int i = 2; i <= gysz; i++)
    {
        if (maxért < megszamol(i))
        {
            maxért = megszamol(i);
            maxind = i;
        }
    }
    Console.WriteLine(maxind);
}

void feladat3()
{
    (int gyarto, int maxar)[] tomb = new (int, int)[n];
    int db = 0;
    for (int i = 0; i <= gysz; i++)
    {
        if (feltmax(i).van)
        {
            tomb[db] = (i, feltmax(i).maxért);
            db++;
        }
    }

    Console.WriteLine(db);
    for (int i = 0; i < db; i++)
    {
        Console.WriteLine(" " + tomb[i].gyarto + " " + tomb[i].maxar);
    }
}

(bool van, int maxért) feltmax(int i)
{
    bool van = false;
    int maxért = 0;

    for (int j = 0; j < n; j++)
    {
        if (!van && cukrok[j].gyarto == i)
        {
            maxért = cukrok[j].ar;
        }
        else if (van && cukrok[j].gyarto == i)
        {
            if (maxért < cukrok[j].ar)
            {
                maxért = cukrok[j].ar;
            }
        }
    }
    return (van, maxért);
}

int megszamol(int i)
{
    int db = 0;
    for (int j = 0; j < n; j++)
    {
        if (cukrok[j].gyarto == i)
        {
            db++;
        }
    }
    return db;
}

void beolvasas()
{
    string[] tmp = Console.ReadLine().Split();
    n = int.Parse(tmp[0]);
    gysz = int.Parse(tmp[1]);
    szfsz = int.Parse(tmp[2]);

    cukrok = new cukor[n];

    for (int i = 0; i < n; i++)
    {
        tmp = Console.ReadLine().Split();
        cukrok[i] = new cukor
        {
            gyarto = int.Parse(tmp[0]),
            fajta = int.Parse(tmp[1]),
            ar = int.Parse(tmp[2])
        };
    }
}

struct cukor
{
    public int gyarto;
    public int fajta;
    public int ar;
}