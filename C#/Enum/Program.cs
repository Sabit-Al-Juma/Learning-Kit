using System.Security.Cryptography.X509Certificates;

class Programs
{
    static void Main(string[] args)
    {
        Console.WriteLine((int)Planets.Pluto + " is a Planet!");
        Console.WriteLine(Planets.jupiter + " is a Planet");
        Console.WriteLine((int)Planets.Earth + " is a part of Planets");

        string Name = PlanetsRadious.Pluto.ToString();
        Console.WriteLine("Planets: " + Name);

        int radious = (int)PlanetsRadious.Venus;
        Console.WriteLine("Radious: " + radious);
    }

        
}

enum Planets
{
    Marcury=1,
    Pluto=2,
    Earth=3,
    Venus=4,
    jupiter=5,
    neptune=6
}
enum PlanetsRadious
{
    Marcury = 11112,
    Pluto = 24353,
    Earth = 35643,
    Venus = 43785,
    jupiter = 58743,
    neptune = 634532
}