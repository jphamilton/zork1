using Zork1.Things;

namespace Zork1.Library.Utilities;

public static class Random
{
    private static Queue<int> _script;

    public static void Script(params int[] rolls)
    {
        _script = new Queue<int>(rolls);
    }

    public static void ClearScript()
    {
        _script = null;
    }

    // >= min && < max
    public static int Number(int min, int max)
    {
        return Next(min, max);
    }

    // >= 0 && < max
    public static int Number(int max)
    {
        return Next(0, max);
    }

    // min to max inclusive
    public static int Between(int min, int max)
    {
        return Next(min, max + 1);
    }

    private static int Next(int minInclusive, int maxExclusive)
    {
        if (_script == null)
        {
            return System.Random.Shared.Next(minInclusive, maxExclusive);
        }

        if (_script.Count == 0)
        {
            throw new InvalidOperationException("Random script exhausted.");
        }

        var value = _script.Dequeue();

        if (value < minInclusive || value >= maxExclusive)
        {
            throw new InvalidOperationException($"Scripted roll {value} is outside {minInclusive}..{maxExclusive - 1}.");
        }

        return value;
    }

    public static bool Probability(int chance)
    {
        if (Flags.Lucky)
        {
            return chance > Number(100);
        }

        return chance > Number(300);
    }
}
