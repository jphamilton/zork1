namespace Zork1.Library;

public class SaveGame
{
    // Values are stored by position. Raise this when objects or their saved properties change.
    public const int CurrentVersion = 2;

    public int Version { get; set; }

    /// <summary>
    /// Object being played, living or dead
    /// </summary>
    public int Player { get; set; }

    public List<SaveObject> X { get; set; } = [];

    /// <summary>
    /// Objects whose Daemon runs every turn, in order
    /// </summary>
    public List<int> Daemons { get; set; } = [];

    public List<SaveTimer> Timers { get; set; } = [];
}

public class SaveTimer
{
    public int Id { get; set; }

    /// <summary>
    /// Method to run on the object, or null for its Daemon
    /// </summary>
    public string Method { get; set; }

    public int Ticks { get; set; }
}
