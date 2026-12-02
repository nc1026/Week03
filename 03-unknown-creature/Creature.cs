public class Creature
{
    private string name;
    private string species;
    private int energy;

    public string Name 
    {
        get
        {
            return name;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new NullReferenceException();
            }
            name = value;
        }
    }

    public string Species 
    {
        get
        {
            return species;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new NullReferenceException();
            }
            species = value;
        }
    }
    public int Energy
    {
        get
        {
            return energy;
        }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Energy can (presumably) not be negative");
            }
            energy = value;
        }
    }
}
