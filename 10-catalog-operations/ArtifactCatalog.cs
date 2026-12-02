public class ArtifactCatalog
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        if (artifact is null)
        {
            throw new NullReferenceException();
        }

        artifacts.Add(artifact);
    }

    public void PrintAll()
    {
        if (artifacts.Count > 0)
        {
            for (int i = 0; i < artifacts.Count; i++)
            {
                Console.WriteLine($"Artifact #{i+1}:\nName: {artifacts[i].Name}\nOrigin: {artifacts[i].Origin}\n");
            }
        }
    }

    public Artifact? FindByName(string name)
    {
        if (!string.IsNullOrEmpty(name))
        {
            for (int i = 0; i < artifacts.Count; i++)
            {
                if (artifacts[i].Name == name)
                {
                    return artifacts[i];
                }
            }
        }
        return null;
    }
}
