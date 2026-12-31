using Zork1.Library;
using Zork1.Library.Locations;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

/// <summary>
/// Commands played with the clock running, as in the real game loop.
/// </summary>
public class TurnTests : BaseTestFixture
{
    public TurnTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
    }

    [Fact]
    public void dying_between_commands_puts_you_back_in_the_forest()
    {
        DieOnTheNextTurn();

        var more = Turn("wait");

        Assert.False(more);
        Assert.Equal(1, State.Deaths);
        Assert.False(Flags.Done);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Contains("Something falls on you.", ConsoleOut);
        Assert.Contains("another chance", ConsoleOut);
    }

    [Fact]
    public void the_third_death_between_commands_ends_the_game()
    {
        State.Deaths = 2;
        DieOnTheNextTurn();

        Assert.False(Turn("wait"));

        Assert.True(Flags.Done);
        Assert.Contains("suicidal maniac", ConsoleOut);
    }

    [Fact]
    public void timers_queued_after_a_death_keep_their_full_time()
    {
        DieOnTheNextTurn();
        Turn("wait");

        Func<bool> timer = () => true;
        Clock.Queue(timer, 5);

        Assert.Equal(5, Clock.Ticks(timer));
    }

    [Fact]
    public void a_death_during_a_command_drops_the_rest_of_the_line()
    {
        Location = Get<DomeRoom>();
        LightTheLamp();

        Assert.False(Turn("jump"));

        Assert.Equal(1, State.Deaths);
        Assert.Same(Get<Forest1>(), Location);
    }

    [Fact]
    public void an_ordinary_command_lets_the_line_continue()
    {
        Assert.True(Turn("wait"));
    }

    [Fact]
    public void a_new_game_forgets_the_last_command()
    {
        Turn("north");
        Assert.Same(Get<NorthOfHouse>(), Location);

        Context.Story.Initialize();
        ClearOutput();

        Assert.False(Turn("again"));
        Assert.Same(Get<WestOfHouse>(), Location);
    }

    [Theory]
    [InlineData("in")]
    [InlineData("west")]
    [InlineData("enter barrow")]
    [InlineData("enter stone door")]
    public void every_way_into_the_barrow_ends_the_game_once(string command)
    {
        Location = Get<StoneBarrow>();

        Turn(command);

        Assert.True(Flags.Done);
        Assert.Same(Get<InsideTheBarrow>(), Location);
        Assert.Equal(2, ConsoleOut.Split("Your score is").Length);
        Assert.Equal(2, ConsoleOut.Split("the door closes inexorably").Length);
    }

    [Fact]
    public void the_songbird_follows_you_through_the_forest_but_not_out_of_it()
    {
        Location = Get<Forest1>();
        State.Lit = true;
        Execute("east");
        Assert.Same(Get<ForestPath>(), Location);

        Assert.True(BirdSings());

        Execute("north");
        Assert.Same(Get<Clearing1>(), Location);

        Assert.False(BirdSings());
    }

    [Fact]
    public void walking_into_the_dark_leaves_you_in_the_real_room()
    {
        Location = Get<Kitchen>();
        State.Lit = true;

        Execute("up");

        Assert.Contains("You have moved into a dark place.", ConsoleOut);
        Assert.Contains("pitch black", ConsoleOut);
        Assert.Same(Get<Attic>(), Location);
        Assert.Empty(Get<Darkness>().Children);
        Assert.False(Get<Attic>().Visited);
    }

    [Fact]
    public void lighting_the_lamp_describes_the_room_you_are_in()
    {
        Inv<BrassLantern>();
        Location = Get<Attic>();

        Turn("light lamp");

        Assert.Contains("This is the attic.", ConsoleOut);
        Assert.True(Get<Attic>().Visited);
    }

    [Fact]
    public void lighting_the_lamp_in_a_beached_boat_is_not_a_move()
    {
        Location = Get<ReservoirSouth>();
        var boat = Here<MagicBoat>();
        player.Move(boat);
        Get<BrassLantern>().Move(player);

        Turn("light lamp");

        Assert.Contains("Reservoir South (in a magic boat)", ConsoleOut);
        Assert.DoesNotContain("You can't go there", ConsoleOut);
        Assert.Same(boat, player.Parent);
    }

    [Theory]
    [InlineData(typeof(DeepCanyon), false)]
    [InlineData(typeof(MaintenanceRoom), false)]
    [InlineData(typeof(Reservoir), false)]
    [InlineData(typeof(ReservoirNorth), false)]
    [InlineData(typeof(ReservoirSouth), false)]
    [InlineData(typeof(FrigidRiver), false)]
    [InlineData(typeof(River2), false)]
    [InlineData(typeof(River3), false)]
    [InlineData(typeof(River1), true)]
    [InlineData(typeof(River4), true)]
    [InlineData(typeof(Dam), true)]
    public void rooms_are_as_light_or_dark_as_the_original(Type room, bool light)
    {
        Assert.Equal(light, Objects.All.Single(x => x.GetType() == room).Light);
    }

    [Fact]
    public void a_locked_or_closed_grating_blocks_both_ways()
    {
        var grating = Get<Grating>();
        grating.Concealed = false;
        Get<PileOfLeaves>().Moved = true;

        foreach (var locked in new[] { true, false })
        {
            grating.Locked = locked;

            Location = Get<Clearing1>();
            ClearOutput();
            Execute("enter grating");
            Assert.Contains("The grating is closed", ConsoleOut);
            Assert.Same(Get<Clearing1>(), Location);

            Location = Get<GratingRoom>();
            LightTheLamp();
            ClearOutput();
            Execute("enter grating");
            Assert.Contains("The grating is closed", ConsoleOut);
            Assert.Same(Get<GratingRoom>(), Location);
        }
    }

    [Fact]
    public void an_open_grating_can_be_entered_from_both_sides()
    {
        LightTheLamp();
        var grating = Get<Grating>();
        grating.Concealed = false;
        grating.Locked = false;
        grating.Open = true;
        Get<PileOfLeaves>().Moved = true;

        Location = Get<Clearing1>();
        Execute("enter grating");
        Assert.Same(Get<GratingRoom>(), Location);

        Execute("enter grating");
        Assert.Same(Get<Clearing1>(), Location);
    }

    [Fact]
    public void the_gate_of_hades_opens_only_after_the_exorcism()
    {
        Location = Get<EntranceToHades>();

        Execute("enter gate");
        Assert.Contains("Some invisible force", ConsoleOut);
        Assert.Same(Get<EntranceToHades>(), Location);

        Flags.LLD = true;
        Execute("enter gate");
        Assert.Same(Get<LandOfTheDead>(), Location);
    }

    private void DieOnTheNextTurn() => Clock.Queue(() => Player.JigsUp("Something falls on you."), 0);

    private static bool BirdSings()
    {
        var sings = false;
        Objects.Get<Songbird>().Daemon = () => sings = true;
        Clock.Run(true);
        return sings;
    }

    private void LightTheLamp()
    {
        var lantern = Inv<BrassLantern>();
        lantern.On = true;
        lantern.Light = true;
    }
}
