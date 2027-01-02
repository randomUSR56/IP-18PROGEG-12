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
int firstDrop = -1;
for (int i = 1; i < n; i++)
{
    if (napok[i].High < napok[i - 1].Low)
    {
        firstDrop = i + 1;
        break;
    }
}
Console.WriteLine(firstDrop);
// d)
Console.WriteLine("#");
int[] days = napok
    .Select((x, i) => (x, day: i + 1))
    .Where(t => t.x.Low <= 0 && t.x.High > 0)
    .Select(t => t.day)
    .ToArray();
Console.WriteLine($"{days.Length} {string.Join(" ", days)}".TrimEnd());
readonly record struct Nap
{
    public int Low { get; init; }
    public int High { get; init; }

    public Nap(int low, int high)
    {
        Low = low;
        High = high;
    }
}