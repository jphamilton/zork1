namespace Zork1.Library;

public static class Context
{
    public static Story Story { get; set; }
    public static Sub Verb { get; set; }
    public static Object Noun { get; set; }
    public static Object Second { get; set; }
    public static Object Winner { get; set; }

    /// <summary>
    /// Set when the player was asked for something else and the current command should not go on to more objects
    /// </summary>
    public static bool Interrupted { get; set; }

}
