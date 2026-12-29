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