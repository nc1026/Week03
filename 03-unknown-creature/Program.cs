using System.Runtime.CompilerServices;

Creature first = new Creature();
Creature second = new Creature();
Creature third = new Creature();

SetValues(first, "First", "Horse", 9000);
SetValues(second, "Second", "Fish", 120);
SetValues(third, "Third", "Bird", 150);

PrintValues(first);
PrintValues(second);
PrintValues(third);

void SetValues(Creature creature, string name, string species, int energy)
{
    if (creature != null)
    {
        creature.Name = name;
        creature.Species = species;
        creature.Energy = energy;
    }
}

void PrintValues(Creature creature)
{
    Console.WriteLine("CREATURE:");
    Console.WriteLine(creature.Name);
    Console.WriteLine(creature.Species);
    Console.WriteLine(creature.Energy);
}