// JMJU5U - Dluhi Dániel
// jmju5u@inf.elte.hu

// deklaralas
// Vasarlas tipus definicio a top-level statementek miatt a file vegere kerult
int n;
int cegek;
Vasarlas[] vasarlasok;

// beolvasas
beolvas(out n, out vasarlasok);

// feldolgozas
feldolgozas(n, out cegek);
// kiiras
kiiras();

void kiiras()
{
    System.Console.Error.Write("\nA teát eladó cégek száma: ");
    System.Console.Write(cegek);
}

bool voltmeg(int i)
{
    int j;
    bool volt;
    
    j = 1;

    while ((j <= i-1) && !(vasarlasok[j-1].teanev == vasarlasok[i-1].teanev))
    {
        j = j+1;
    }
    volt = j <= i-1;

    return volt;
}

void feldolgozas(int n, out int cegek)
{
    cegek = 0;
    for (int i = 1; i <= n; i++)
    {
        if (!voltmeg(i))
        {
            cegek = cegek + 1;
        }
    }
}

void beolvas(out int n, out Vasarlas[] vasarlasok)
{
    // n: 1 es 100 kozotti egesz szam
    bool joe;
    do
    {
        System.Console.Error.Write("\nn: ");
        joe = int.TryParse(Console.ReadLine(), out n) && n >= 1 && n <= 100;
        if (!joe)
        {
            System.Console.Error.WriteLine("\n1 és 100 közötti egész számot adj meg!");
        }
    } while (!joe);

    // vasarlasok: soronkent a teanev (nem ures), majd a mennyiseg (pozitiv egesz szam)
    vasarlasok = new Vasarlas[n];
    for (int i = 0; i < n; i++)
    {
        string? teanev;
        do
        {
            System.Console.Error.Write($"\n{i + 1}. teanev: ");
            teanev = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(teanev))
            {
                System.Console.Error.WriteLine("\nA teanév nem lehet üres!");
            }
        } while (string.IsNullOrEmpty(teanev));

        int mennyiseg;
        do
        {
            System.Console.Error.Write($"\n{i + 1}. mennyiseg: ");
            joe = int.TryParse(Console.ReadLine(), out mennyiseg) && mennyiseg >= 1;
            if (!joe)
            {
                System.Console.Error.WriteLine("\nPozitív egész számot adj meg!");
            }
        } while (!joe);

        vasarlasok[i] = new Vasarlas(teanev, mennyiseg);
    }
}

public struct Vasarlas
{
    public string teanev { get; private set; }
    public int mennyiseg { get; private set;}

    public Vasarlas(string teanev, int mennyiseg)
    {
        this.teanev = teanev;
        this.mennyiseg = mennyiseg;
    }
}
