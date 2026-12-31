using Zork1.Library;
using Zork1.Library.Functions;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class ThiefTests : BaseTestFixture
{
    public ThiefTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
    }

    [Fact]
    public void he_steps_to_the_next_dry_room_instead_of_teleporting()
    {
        var route = Patrol();

        foreach (var room in route.Take(4))
        {
            room.Visited = false;
        }

        var thief = Get<Thief>();
        thief.Move(route[0]);
        thief.Concealed = true;

        Clock.Run(true);
        Assert.Same(route[1], thief.Parent);

        Clock.Run(true);
        Assert.Same(route[2], thief.Parent);
    }

    [Fact]
    public void he_appears_in_the_dark_and_not_in_a_lit_room()
    {
        var thief = Get<Thief>();
        thief.Concealed = true;
        Flags.ThiefHere = false;
        Location = Get<Cellar>();
        thief.Move(Location);

        Random.Script(0);

        Clock.Run(true);

        Assert.Contains("casually leaning against", ConsoleOut);

        ClearOutput();
        Flags.ThiefHere = false;
        thief.Concealed = true;
        Location = Get<Gallery>();
        Location.Visited = false;
        thief.Move(Location);

        Clock.Run(true);

        Assert.DoesNotContain("casually leaning against", ConsoleOut);
    }

    [Fact]
    public void valueless_junk_can_fall_out_of_the_bag_but_not_the_bag_itself()
    {
        var route = Patrol();
        route[0].Visited = false;
        route[1].Visited = false;

        var thief = Get<Thief>();
        thief.Move(route[0]);
        thief.Concealed = true;

        var leaflet = Get<Advertisement>();
        leaflet.Move(thief);

        Random.Script(0);

        Clock.Run(true);

        Assert.Same(route[1], leaflet.Parent);
        Assert.Same(thief, Get<Stiletto>().Parent);
        Assert.Same(thief, Get<LargeBag>().Parent);
    }

    [Fact]
    public void treasures_he_left_in_the_treasure_room_reappear_when_he_dies()
    {
        Location = Get<TreasureRoom>();
        var thief = Here<Thief>();
        var diamond = Get<HugeDiamond>();
        diamond.Move(Location);
        diamond.Concealed = true;

        thief.OnKilled();

        Assert.False(diamond.Concealed);
        Assert.DoesNotContain("His booty remains", ConsoleOut);
    }

    [Fact]
    public void rob_rolls_the_odds_once_per_treasure()
    {
        var room = Get<Cellar>();
        var egg = Get<JeweledEgg>();
        var skull = Get<CrystalSkull>();
        egg.Move(room);
        skull.Move(room);
        egg.Concealed = false;
        skull.Concealed = false;

        var thief = Get<Thief>();
        Random.Script(0, 80);

        Assert.True(Rob.Run(room, thief, 75));
        Assert.Same(thief, egg.Parent);
        Assert.True(egg.Concealed);
        Assert.Same(room, skull.Parent);
    }

    [Fact]
    public void a_gift_wakes_him_and_he_goes_back_to_work()
    {
        var thief = OutCold<Cellar>();

        Execute("give lunch to thief");

        Assert.Contains("suddenly recovers consciousness", ConsoleOut);
        Assert.Equal(5, thief.Strength);
        Assert.Contains("vicious-looking stiletto", thief.Description);
        Assert.Same(thief, Get<Stiletto>().Parent);
        Assert.True(Clock.IsRunning(thief));
    }

    [Fact]
    public void he_catches_what_you_throw_at_him()
    {
        Location = Get<Cellar>();
        var thief = Appear();
        var egg = Inv<JeweledEgg>();

        Execute("throw egg at thief");

        Assert.Contains("unexpected generosity", ConsoleOut);
        Assert.Same(thief, egg.Parent);
        Assert.True(thief.Engrossed);
    }

    [Fact]
    public void he_defends_his_hideaway_every_time()
    {
        var thief = Get<Thief>();
        Flags.AlwaysLit = true;
        thief.Move(Get<Cellar>());
        Location = Get<CyclopsRoom>();

        Assert.True(Clock.IsRunning(thief));
        player.GoTo<TreasureRoom>();
        Assert.Contains("scream of anguish", ConsoleOut);
        Assert.Same(Location, thief.Parent);
        Assert.True(thief.Fight);
        Assert.True(Clock.IsRunning(thief));

        Location = Get<CyclopsRoom>();
        thief.Move(Get<Cellar>());
        thief.Fight = false;
        ClearOutput();
        player.GoTo<TreasureRoom>();

        Assert.Contains("scream of anguish", ConsoleOut);
        Assert.Same(Location, thief.Parent);
        Assert.True(thief.Fight);
    }

    [Fact]
    public void dead_or_unconscious_he_does_not_come_back_to_defend_it()
    {
        Flags.AlwaysLit = true;
        var thief = OutCold<Cellar>();

        player.GoTo<TreasureRoom>();

        Assert.DoesNotContain("scream of anguish", ConsoleOut);
        Assert.Same(Get<Cellar>(), thief.Parent);
    }

    [Fact]
    public void his_booty_can_be_picked_up_wherever_he_dies()
    {
        Location = Get<Cellar>();
        Flags.AlwaysLit = true;
        var thief = Appear();
        var egg = Get<JeweledEgg>();
        egg.Move(thief);
        egg.Concealed = true;

        thief.OnKilled();
        thief.Remove();

        Assert.Contains("His booty remains", ConsoleOut);
        Assert.False(egg.Concealed);

        Execute("take egg");

        Assert.Same(player, egg.Parent);
    }

    [Fact]
    public void a_near_miss_frightens_him_into_dropping_his_loot()
    {
        Location = Get<Cellar>();
        Flags.AlwaysLit = true;
        var thief = Appear();
        var egg = Get<JeweledEgg>();
        egg.Move(thief);
        egg.Concealed = true;
        Inv<NastyKnife>();
        Random.Script(0);

        Execute("throw nasty knife at thief");

        Assert.Contains("the contents of his bag fall on the floor", ConsoleOut);
        Assert.Same(Get<Cellar>(), egg.Parent);
        Assert.False(egg.Concealed);
        Assert.True(thief.Concealed);
        Assert.Same(thief, Get<LargeBag>().Parent);
        Assert.Same(thief, Get<Stiletto>().Parent);
    }

    private Thief Appear()
    {
        Flags.AlwaysLit = true;
        var thief = Here<Thief>();
        thief.Concealed = false;
        return thief;
    }

    private Thief OutCold<T>() where T : Room
    {
        Location = Get<T>();
        Inv<Lunch>();
        var thief = Appear();
        thief.Strength = -5;
        thief.OnKnockedOut();
        Assert.False(Clock.IsRunning(thief));
        ClearOutput();
        return thief;
    }

    private static List<Room> Patrol()
    {
        return Objects.All
            .OfType<Room>()
            .Where(room => room is not Door && !room.Sacred && room.DryLand)
            .OrderBy(room => room.GetType().FullName, StringComparer.Ordinal)
            .ToList();
    }
}
