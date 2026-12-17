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

    private static List<Room> Patrol()
    {
        return Objects.All
            .OfType<Room>()
            .Where(room => room is not Door && !room.Sacred && room.DryLand)
            .OrderBy(room => room.GetType().FullName, StringComparer.Ordinal)
            .ToList();
    }
}
