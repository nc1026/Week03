List<Artifact> artifacts = new List<Artifact>();

artifacts.Add(new Artifact("Rubber Duck", "China", 1));
artifacts.Add(new Artifact("TV", "China", 99));
artifacts.Add(new Artifact("Router", "China", 999));
artifacts.Add(new Artifact("Door Camera", "China", 500));

Console.WriteLine($"Count: {artifacts.Count}\n");

PrintList();

artifacts.Add(new Artifact("Handbag", "China", 1));

Console.WriteLine($"Count: {artifacts.Count}\n");

PrintList();

void PrintList()
{
    foreach (var artifact in artifacts)
    {
        Console.WriteLine($"Name: {artifact.Name}\nOrigin: {artifact.Origin}\nRisk: {artifact.Risk}\n");
    }
}

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.
