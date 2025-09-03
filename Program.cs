
string nom1 = "keno";
string nom2 = "Elie";
int laj = 22;
string nom3;
nom3 = Console.ReadLine();
if (nom3 == nom1)
{
    System.Console.WriteLine($"Hello {nom1} laj ou se {laj}");
}
else if (nom3 == nom2)
{
    System.Console.WriteLine($"Hello {nom2}");
}
else
{
    System.Console.WriteLine("Mwen pa konnenw!");
}