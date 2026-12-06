// Idiomatic C# version of Program.cs (not compiled, see AdamEva.csproj)

int n = int.Parse(Console.ReadLine()!);
string games = Console.ReadLine()!;

int adam = games.Count(c => c == 'A');
int eva = n - adam;

Console.WriteLine(Winner(adam, eva));

static string Winner(int adam, int eva) => adam.CompareTo(eva) switch
{
    > 0 => "ADAM",
    < 0 => "EVA",
    _ => "DONTETLEN"
};
