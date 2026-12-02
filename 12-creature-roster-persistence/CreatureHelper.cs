#nullable enable

public class CreatureHelper
{
    public string? CreatureToString(Creature creature)
    {
        if (creature != null)
        {
            return $"{creature.Name}|{creature.Species}|{creature.Energy}";
        }
        else
        {
            return null;
        }
    }

    public Creature? StringToCreature(string creatureString)
    {
        string creatureName = "";
        string creatureSpecies = "";
        int creatureEnergy = 0;

        string[] creatureArray = creatureString.Split('|');

        if (creatureArray.Length == 3)
        {
            for (int i = 0; i < creatureArray.Length; i++)
            {
                if (i == 0)
                {
                    creatureName = creatureArray[i];
                }
                else if (i == 1)
                {
                    creatureSpecies = creatureArray[i];
                }
                else if (i == 2)
                {
                    creatureEnergy = 0;
                    int.TryParse(creatureArray[i], out creatureEnergy);
                }
            }
            return new Creature(creatureName, creatureSpecies, creatureEnergy);
        }
        return null;
    }

    public void PrintCreatures(List<Creature> creatures)
    {
        if (creatures.Count > 0)
        {
            Console.WriteLine($"Creature count: {creatures.Count}\n");
            foreach (var creature in creatures)
            {
                Console.WriteLine($"Creature Name: {creature.Name}\nSpecies: {creature.Species}\nEnergy: {creature.Energy}\n");
            }
        }
        else
        {
            Console.WriteLine("Invalid list");
        }
    }
}