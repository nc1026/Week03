ArtifactCatalog catalog = new ArtifactCatalog();
catalog.Add(new Artifact("Echo Stone", "Moon"));
catalog.Add(new Artifact("Glass Seed", "Mars"));

catalog.PrintAll();

Find("Glass Seed");
Find("Something Else");

void Find(string name)
{
    Artifact? found = catalog.FindByName(name);
    Console.WriteLine(found is null ? $"Not found: {name}" : $"Found: {found.Name}");
}