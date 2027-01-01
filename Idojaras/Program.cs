int n = int.Parse(Console.ReadLine()!);

Nap[] napok = Enumerable.Range(1, n)
    .Select(i =>
    {
        string[] s = Console.ReadLine()!.Split();
        return new Nap(i, int.Parse(s[0]), int.Parse(s[1]));
    })
    .ToArray();   // important: without this, every query would read stdin again

// 1. number of days with frost
Console.WriteLine("#");
Console.WriteLine(napok.Count(x => x.Fagy));

// 2. largest difference (MaxBy keeps the first one on a tie)
Console.WriteLine("#");
Console.WriteLine(napok.MaxBy(x => x.Max - x.Min).Sorszam);

// 3. first day whose max is below the previous day's min
Console.WriteLine("#");
Console.WriteLine(napok
    .Skip(1)
    .Where((x, i) => x.Max < napok[i].Min)   // napok[i] is the previous day
    .Select(x => x.Sorszam)
    .FirstOrDefault(-1));

// 4. days with both frost and thaw
Console.WriteLine("#");
var both = napok.Where(x => x.Fagy && x.Olvad).Select(x => x.Sorszam).ToList();
Console.WriteLine(string.Join(" ", both.Prepend(both.Count)));

// type declarations must come after the top-level statements
readonly record struct Nap(int Sorszam, int Min, int Max)
{
    public bool Fagy => Min <= 0;
    public bool Olvad => Max > 0;
}