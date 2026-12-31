using System.Text.Json;
using Zork1.Library;

namespace Zork1.Handlers;

public abstract class GameFile : Sub
{
    public static string SaveDirectory { get; set; }

    protected string Encode(string data)
    {
        var raw = System.Text.Encoding.UTF8.GetBytes(data);
        return Convert.ToBase64String(raw);
    }

    protected string Decode(string data)
    {
        var bytes = Convert.FromBase64String(data);
        return System.Text.Encoding.UTF8.GetString(bytes);
    }

    protected string GetFile(bool save, out bool aborted)
    {
        aborted = false;

        var slot = GetSlot();

        if (slot == null)
        {
            aborted = true;
            return null;
        }

        var file = $"SLOT{slot}";
        var dir = string.IsNullOrEmpty(SaveDirectory)
            ? Path.GetDirectoryName(Context.Story.GetType().Assembly.Location)
            : SaveDirectory;
        var path = Path.Combine(dir, file);

        if (!save && !File.Exists(path))
        {
            return null;
        }

        return path;
    }

    protected int? GetSlot()
    {
        Output.Print("Type backspace to abort");
        Output.Write("Position (0-9) (default = 0): ");

        while (true)
        {
            var key = KeyInput.Read();

            if (key.Key == ConsoleKey.Backspace)
            {
                Output.NewLine();
                return null;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                Output.NewLine();
                return 0;
            }

            if (key.Key >= ConsoleKey.D0 && key.Key <= ConsoleKey.D9)
            {
                Output.Write(key.KeyChar.ToString());
                Output.NewLine();
                return int.Parse(key.KeyChar.ToString());
            }
        }
    }
}

public class Save : GameFile
{
    public override bool NoTurn => true;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters = { new SaveObjectConverter() },
        IgnoreReadOnlyProperties = true,
        PropertyNameCaseInsensitive = true,
    };

    public override bool Handler(Object noun, Object second)
    {
        var path = GetFile(true, out var aborted);

        if (aborted)
        {
            return Print("Aborted.");
        }

        try
        {
            var objects = Objects.All.Where(x => x.Id != 0).Select(x => new SaveObject(x)).ToList();

            var saveGame = new SaveGame
            {
                Version = SaveGame.CurrentVersion,
                Player = player.Id,
                X = objects,
            };

            Clock.SaveTo(saveGame);

            var json = JsonSerializer.Serialize(saveGame, SerializerOptions);
            var encoded = Encode(json);

            File.WriteAllText(path, encoded);

            Print("Ok.");
        }
        catch
        {
            return Print("Unable to save game.");
        }

        return true;
    }
}
