string path = "blackbox.txt";

var fileContents = LoadFile(path);

foreach (var line in fileContents)
{
    Console.WriteLine(line);
}

void InitializeFile(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine("File does not exist, creating and seeding file");

        List<string> seedData = new List<string>();
        seedData.Add("Taxiing");
        seedData.Add("Takeoff");
        seedData.Add("Turbulence");

        File.WriteAllLines(path, seedData);
    }
}

List<string> LoadFile(string path)
{
    if (!File.Exists(path))
    {
        InitializeFile(path);
    }

    return File.ReadAllLines(path).ToList();
}