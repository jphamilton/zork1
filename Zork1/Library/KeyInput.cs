namespace Zork1.Library;

public static class KeyInput
{
    private static Queue<ConsoleKeyInfo> _queued;

    public static void UseQueue()
    {
        _queued = new Queue<ConsoleKeyInfo>();
    }

    public static void Push(ConsoleKey key)
    {
        if (_queued == null)
        {
            UseQueue();
        }

        _queued.Enqueue(new ConsoleKeyInfo(CharFor(key), key, false, false, false));
    }

    public static ConsoleKeyInfo Read()
    {
        if (_queued == null)
        {
            return Console.ReadKey(intercept: true);
        }

        if (_queued.Count == 0)
        {
            throw new InvalidOperationException("No key input queued.");
        }

        return _queued.Dequeue();
    }

    private static char CharFor(ConsoleKey key)
    {
        if (key >= ConsoleKey.D0 && key <= ConsoleKey.D9)
        {
            return (char)('0' + (key - ConsoleKey.D0));
        }

        if (key == ConsoleKey.Enter)
        {
            return '\r';
        }

        if (key == ConsoleKey.Backspace)
        {
            return '\b';
        }

        return '\0';
    }
}
