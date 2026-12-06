// deklaralas
// Be:
int n;
char[] jatekok;

// Sa:
int adamc;
int evac;

// Ki:
string tobbszgy;

// beolvasas
n = int.Parse(Console.ReadLine());
jatekok = new char[n];

string input = Console.ReadLine();
int k = 0;
foreach (char letter in input)
{
    jatekok[k] = letter;
    k++;
}

// feldolgozas
adamc = 0;
for (int i = 1; i <= n; i++)
{
    if (jatekok[i-1] == 'A')
    {
        adamc = adamc+1;
    }
}
evac = n-adamc;
tobbszgy = gyoztes(adamc, evac);

// kiiras
System.Console.WriteLine(tobbszgy);

string gyoztes(int a, int e)
{
    string dontes;
    if (a>e)
    {
        dontes = "ADAM";
    }
    else if (a<e)
    {
        dontes = "EVA";
    }
    else // elteres a tervezestol
    {
        dontes = "DONTETLEN";
    }

    return dontes;
}