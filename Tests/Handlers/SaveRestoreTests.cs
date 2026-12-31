using Zork1.Handlers;
using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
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
    public void a_lit_lamp_keeps_draining()
    {
        var lantern = Inv<BrassLantern>();
        Execute("light lamp");
        Clock.Run(true);
        var left = Clock.Ticks(lantern);
        var stage = lantern.TimeLeft;

        SaveAndReload();

        lantern = Get<BrassLantern>();
        Assert.True(lantern.On);
        Assert.Equal(stage, lantern.TimeLeft);
        Assert.Equal(left, Clock.Ticks(lantern));

        Clock.Run(true);
        Assert.True(lantern.TimeLeft < stage || Clock.Ticks(lantern) < left);
    }

    [Fact]
    public void daemons_keep_running_or_stay_stopped()
    {
        Clock.Interrupt<Thief>();
        Get<Cyclops>().StartDaemon();

        SaveAndReload();

        // the cyclops has a turn and the thief does not
        Location = Get<CyclopsRoom>();
        var thief = Get<Thief>();
        var hideout = thief.Parent;
        ClearOutput();
        Clock.Run(true);

        Assert.Equal(1, Get<Cyclops>().Cyclowrath);
        Assert.Same(hideout, thief.Parent);
    }

    [Fact]
    public void a_draining_reservoir_finishes_draining()
    {
        Flags.DamOpen = true;
        Clock.Queue(Get<Dam>().LowerWater, 2);

        SaveAndReload();

        Assert.Equal(2, Clock.Ticks(Get<Dam>().LowerWater));
        for (var i = 0; i < 3; i++)
        {
            Clock.Run(true);
        }

        Assert.True(Flags.LowTide);
    }

    [Fact]
    public void the_river_keeps_flowing_and_you_stay_aboard()
    {
        var boat = Get<MagicBoat>();
        boat.Move(Get<River4>());
        player.Move(boat);
        Get<River>().Start(Get<River4>());

        SaveAndReload();

        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Same(Get<River4>(), Location);
        Assert.Equal(4, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void a_burning_match_and_a_hot_bell_are_remembered()
    {
        Clock.Queue(Get<Matchbook>().MatchDaemon, 2);
        Clock.Queue(Get<RedHotBell>().CoolBell, 9);

        SaveAndReload();

        Assert.Equal(2, Clock.Ticks(Get<Matchbook>().MatchDaemon));
        Assert.Equal(9, Clock.Ticks(Get<RedHotBell>().CoolBell));
    }

    [Fact]
    public void wounds_still_heal()
    {
        player.Strength = -2;
        State.LoadMax = 80;
        Clock.Queue<HealFunction>(30);

        SaveAndReload();

        Assert.Equal(-2, player.Strength);
        Assert.Equal(80, State.LoadMax);
        Assert.Equal(30, Clock.Ticks(Get<HealFunction>()));
    }

    [Fact]
    public void a_spirit_stays_a_spirit()
    {
        Get<Altar>().Visited = true;
        Zork1.Library.Command.Die(new DeathException("You fall."));
        Assert.Same(Get<Spirit>(), player);

        SaveAndReload();

        Assert.True(Flags.Dead);
        Assert.Same(Get<Spirit>(), player);
        Assert.Same(Get<EntranceToHades>(), Location);
    }

    [Fact]
    public void the_basket_stays_where_it_was_left()
    {
        Location = Get<ShaftRoom>();
        State.Lit = Flags.AlwaysLit = true;
        Execute("lower basket");
        Assert.Same(Get<DraftyRoom>(), Get<Basket1>().Parent);

        SaveAndReload();
        ClearOutput();
        Execute("raise basket");

        Assert.Contains("raised to the top", ConsoleOut);
        Assert.Same(Get<ShaftRoom>(), Get<Basket1>().Parent);
    }

    [Fact]
    public void an_unconscious_troll_stays_unconscious()
    {
        var troll = Get<Troll>();
        troll.Strength = -2;
        troll.OnKnockedOut();
        troll.WakeUpChance = 50;
        var description = troll.Description;

        SaveAndReload();

        troll = Get<Troll>();
        Assert.Equal(-2, troll.Strength);
        Assert.Equal(description, troll.Description);
        Assert.Equal(50, troll.Definition.WakeUpChance);
    }

    [Fact]
    public void private_progress_is_kept()
    {
        Get<Sand>().BeachDig = 2;
        Get<EntranceToHades>().TimeLeft = 4;
        Get<Painting>().Description = "Ruined.";

        SaveAndReload();

        Assert.Equal(2, Get<Sand>().BeachDig);
        Assert.Equal(4, Get<EntranceToHades>().TimeLeft);
        Assert.Equal("Ruined.", Get<Painting>().Description);
    }

    [Fact]
    public void it_still_means_the_same_thing()
    {
        SetLast.Object<Mailbox>();

        SaveAndReload(() => SetLast.Object<BrassLantern>());

        Assert.Same(Get<Mailbox>(), Last.Noun);
    }

    [Fact]
    public void things_are_still_listed_in_the_same_order()
    {
        var room = Get<LivingRoom>();
        Get<Lunch>().Move(room);
        Get<BrassLantern>().Move(room);
        var order = room.Children.Select(x => x.Id).ToList();

        SaveAndReload();

        Assert.Equal(order, Get<LivingRoom>().Children.Select(x => x.Id));
    }

    [Theory]
    [InlineData("not a saved game")]
    [InlineData("eyJYIjpbXX0=")] // {"X":[]}, no version
    public void a_file_that_cannot_be_used_leaves_the_game_alone(string content)
    {
        File.WriteAllText(Path.Combine(_directory, "SLOT0"), content);
        CheckRefused();
    }

    [Fact]
    public void a_file_damaged_at_the_end_leaves_the_game_alone()
    {
        KeyInput.Push(ConsoleKey.Enter);
        new Save().Handler();
        var path = Path.Combine(_directory, "SLOT0");
        var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(File.ReadAllText(path)));

        // the last timer or daemon points at an object that does not exist
        json = json.Replace("\"Daemons\":[", "\"Daemons\":[99999,");
        File.WriteAllText(path, Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json)));

        CheckRefused();
    }

    [Fact]
    public void a_new_game_starts_with_nothing_left_over()
    {
        Get<Basket1>().Move(Get<DraftyRoom>());
        Context.Story.Initialize();
        Context.Story.Initialize();

        Assert.All(CoalMine.CoalMineRooms.List, x => Assert.Contains(Objects.All, o => ReferenceEquals(o, x)));

        Location = Get<ShaftRoom>();
        Flags.AlwaysLit = true;
        ClearOutput();
        Execute("lower basket");
        Assert.Contains("lowered to the bottom", ConsoleOut);
    }

    private void CheckRefused()
    {
        Location = Get<Kitchen>();
        Inv<Lunch>();
        KeyInput.Push(ConsoleKey.Enter);
        ClearOutput();

        Assert.True(new Restore().Handler());

        Assert.Contains("Unable to restore game.", ConsoleOut);
        Assert.Same(Get<Kitchen>(), Location);
        Assert.Same(player, Get<Lunch>().Parent);
    }

    private void SaveAndReload(Action between = null)
    {
        KeyInput.Push(ConsoleKey.Enter);
        new Save().Handler();
        Assert.Contains("Ok.", ConsoleOut);

        Context.Story.Initialize();
        between?.Invoke();

        KeyInput.Push(ConsoleKey.Enter);
        ClearOutput();
        new Restore().Handler();
        Assert.DoesNotContain("Unable", ConsoleOut);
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
