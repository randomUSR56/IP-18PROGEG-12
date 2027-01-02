// declare
int n;
Nap[] napok;

// set n
n = int.Parse(Console.ReadLine()!);

// init napok
napok = new Nap[n];

// set napok
for (int i = 0; i < n; i++)
{
    string[] line = Console.ReadLine()!.Split();
    int low = int.Parse(line[0]);
    int high = int.Parse(line[1]);
    napok[i] = new Nap(low, high);
}

// a)
Console.WriteLine("#");
Console.WriteLine(
    napok.Where(x => (x.Low <= 0)).Count()
);
// b)
Console.WriteLine("#");
Console.WriteLine(
    ((napok.IndexOf(napok.MaxBy(x => x.High - x.Low)))+1)
);
// c)
Console.WriteLine("#");
bool found = false;
int k = 1;
do
{
    if (!found && !(napok[k].High < napok[k-1].Low))
    {
        k++;
        continue;
    }
    else if (!found && (napok[k].High < napok[k-1].Low))
    {
        found = true;
    }
} while (!found);
Console.WriteLine(k+1);

//napok.Where(x => x.High < napok.Previous(x => x.Low)).FirstOrDefault(-1);
// d)
Console.WriteLine("#");
Console.WriteLine(napok.IndexOf(napok.Where(x => x.Low <= 0 && x.High > 0).First())+1);

readonly record struct Nap
{
    public int Low { get; init; }
    public int High { get; init; }

    public Nap(int low, int high)
    {
        if (low > high)
        {
            throw new Exception("Low cannot be greater than High.");
        }

        Low = low;
        High = high;
    }
}