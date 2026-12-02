using System.Runtime.CompilerServices;

string path = "creatures.txt";

CreatureHelper helper = new CreatureHelper();

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

InitializeFile(path);

List<Creature> creaturesFromFile = LoadFile(path);

helper.PrintCreatures(creaturesFromFile);




void InitializeFile(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine("File does not exist, creating and seeding file");
        
        List<string> convertedStrings = new List<string>();

        foreach (var creature in creatures)
        {
            string text = helper.CreatureToString(creature);
            
            if (!string.IsNullOrEmpty(text))
            {
                convertedStrings.Add(text);
            }
        }

        File.WriteAllLines(path, convertedStrings);
    }
}

List<Creature> LoadFile(string path)
{
    if (!File.Exists(path))
    {
        InitializeFile(path);
    }

    var stringsFromFile = File.ReadAllLines(path);

    List<Creature> creaturesFromFile = new List<Creature>();

    foreach (var text in stringsFromFile)
    {
        Creature creature = helper.StringToCreature(text);
        if (creature != null)
        {
            creaturesFromFile.Add(creature);
        }
    }

    return creaturesFromFile;
}