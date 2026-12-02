#nullable enable

public class CreatureHelper
{
    public string? CreatureToString(Creature creature)
    {
        if (creature != null)
        {
            return $"{creature.Name}|{creature.Species}|{creature.Energy}";
        }
        return null;
    }

    public Creature? StringToCreature(string creatureString)
    {
        string creatureName = "";
        string creatureSpecies = "";
        int creatureEnergy = 0;

        string[] creatureArray = creatureString.Split('|');

        if (creatureArray.Length == 3)
        {
            creatureName = creatureArray[0];
            creatureSpecies = creatureArray[1];
            int.TryParse(creatureArray[2], out creatureEnergy);
        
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