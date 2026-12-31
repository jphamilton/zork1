using System.Text.Json;
using Zork1.Library;
using Zork1.Library.Things;

namespace Zork1.Handlers;

public class Restore : GameFile
{
    public override bool NoTurn => true;

    public override bool Handler(Object noun, Object second)
    {
        var path = GetFile(false, out var aborted);

        if (aborted)
        {
            return Print("Aborted.");
        }

        if (path == null)
        {
            return Print("Unable to restore game.");
        }

        try
        {
            var encoded = File.ReadAllText(path);
            var json = Decode(encoded);

            var options = new JsonSerializerOptions
            {
                IgnoreReadOnlyProperties = true,
                PropertyNameCaseInsensitive = true,
            };

            var game = JsonSerializer.Deserialize<SaveGame>(json, options);

            // the current game goes on untouched if this file can't be used
            SaveObjectConverter.Validate(game);

            foreach (var w in game.X)
            {
                SaveObjectConverter.Restore(w);
            }

            Player.Set(Objects.All.First(x => x.Id == game.Player));
            Context.Winner = Player.Instance;
            Clock.RestoreFrom(game);

            CurrentRoom.Look(true);

            return true;
        }
        catch
        {
            return Print("Unable to restore game.");
        }
    }
}
