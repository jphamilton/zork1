using Zork1.Handlers;
using Zork1.Library;
using Zork1.Rooms;
using Zork1.Things;

namespace Tests.Handlers;

public class SaveRestoreTests : BaseTestFixture
{
    private readonly string _directory;

    public SaveRestoreTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "zork-save-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        GameFile.SaveDirectory = _directory;
    }

    public override void Dispose()
    {
        base.Dispose();

        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void round_trip_restores_location_inventory_and_flag()
    {
        var kitchen = Get<Kitchen>();
        var livingRoom = Get<LivingRoom>();
        var lantern = Get<BrassLantern>();

        Location = kitchen;
        lantern.Move(player);
        Flags.RugMoved = true;

        KeyInput.Push(ConsoleKey.D3);
        Assert.True(new Save().Handler(), ConsoleOut);
        Assert.True(File.Exists(Path.Combine(_directory, "SLOT3")));

        Location = livingRoom;
        lantern.Move(livingRoom);
        Flags.RugMoved = false;

        KeyInput.Push(ConsoleKey.D3);
        Assert.True(new Restore().Handler(), ConsoleOut);

        Assert.Same(kitchen, Location);
        Assert.Same(player, lantern.Parent);
        Assert.True(Flags.RugMoved);
    }

    [Fact]
    public void enter_selects_slot_zero()
    {
        KeyInput.Push(ConsoleKey.Enter);

        Assert.True(new Save().Handler(), ConsoleOut);

        Assert.Contains("Ok.", ConsoleOut);
        Assert.True(File.Exists(Path.Combine(_directory, "SLOT0")));
        Assert.False(File.Exists(Path.Combine(_directory, "SLOT1")));
    }

    [Fact]
    public void backspace_aborts_without_writing()
    {
        KeyInput.Push(ConsoleKey.Backspace);

        Assert.True(new Save().Handler(), ConsoleOut);

        Assert.Contains("Aborted.", ConsoleOut);
        Assert.DoesNotContain("Unable to save game.", ConsoleOut);
        Assert.Empty(Directory.GetFiles(_directory));
    }

    [Fact]
    public void restore_of_missing_slot_fails()
    {
        KeyInput.Push(ConsoleKey.D8);

        Assert.True(new Restore().Handler(), ConsoleOut);

        Assert.Contains("Unable to restore game.", ConsoleOut);
        Assert.DoesNotContain("Aborted.", ConsoleOut);
        Assert.Empty(Directory.GetFiles(_directory));
    }
}
