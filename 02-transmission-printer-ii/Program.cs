class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");
        PrintTransmission("Dock", "Gate jammed", true);
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }

    static void PrintTransmission(string sender, string message, bool priority)
    {
        if (priority)
            Console.WriteLine($"PRIORITY - [{sender}] {message}");
        else
            Console.WriteLine($"[{sender}] {message}");
    }
}