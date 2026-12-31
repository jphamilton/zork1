using Zork1.Handlers;
using Zork1.Library;
using Zork1.Library.Parsing;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class TimeAndWeightTests : BaseTestFixture
{
    public TimeAndWeightTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Theory]
    [InlineData(200, "The lamp appears a bit dimmer.")]
    [InlineData(300, "The lamp is definitely dimmer now.")]
    [InlineData(370, "The lamp is nearly out.")]
    [InlineData(385, "You'd better have more light than from the brass lantern.")]
    public void the_lamp_warns_you_as_it_runs_down(int turns, string message)
    {
        Inv<BrassLantern>();
        Execute("light lamp");

        Tick(turns - 1);
        Assert.DoesNotContain(message, ConsoleOut);
        Assert.True(Get<BrassLantern>().Light);

        ClearOutput();
        Tick(1);
        Assert.Contains(message, ConsoleOut);
        Assert.Equal(turns < 385, Get<BrassLantern>().Light);
    }

    [Theory]
    [InlineData(40, "The candles grow shorter.")]
    [InlineData(60, "The candles are becoming quite short.")]
    [InlineData(70, "The candles won't last long now.")]
    [InlineData(75, "You'd better have more light than from the pair of candles.")]
    public void the_candles_warn_you_as_they_burn_down(int turns, string message)
    {
        var candles = Here<PairOfCandles>();
        Execute("take candles");

        Tick(turns - 1);
        Assert.DoesNotContain(message, ConsoleOut);
        Assert.True(candles.Light);

        ClearOutput();
        Tick(1);
        Assert.Contains(message, ConsoleOut);
        Assert.Equal(turns < 75, candles.Light);
    }

    [Fact]
    public void candles_left_behind_still_burn_out()
    {
        var candles = Here<PairOfCandles>();
        Execute("take candles");
        candles.Move(Get<Altar>());

        Tick(75);

        Assert.False(candles.Light);
        Assert.DoesNotContain("more light", ConsoleOut);
    }

    [Theory]
    [InlineData("brief")]
    [InlineData("verbose")]
    [InlineData("superbrief")]
    [InlineData("version")]
    [InlineData("score")]
    public void some_commands_take_no_time(string command)
    {
        var lantern = Inv<BrassLantern>();
        Execute("light lamp");
        var left = lantern.TimeLeft;

        Turn(command);

        Assert.Equal(left, lantern.TimeLeft);
        Assert.Equal(0, State.Moves);

        Turn("wait");

        Assert.True(lantern.TimeLeft < left);
    }

    [Fact]
    public void saving_and_restoring_take_no_time()
    {
        Assert.True(new Save().NoTurn);
        Assert.True(new Restore().NoTurn);
        Assert.True(new Tell().NoTurn);
        Assert.True(new Say().NoTurn);
        Assert.False(new Wait().NoTurn);
    }

    [Fact]
    public void putting_out_a_match_is_said_once()
    {
        var match = Inv<Matchbook>();
        Execute("light match");
        Assert.True(match.Flame);

        Turn("extinguish match");
        Tick(4);

        Assert.False(match.Flame);
        Assert.Contains("The match is out.", ConsoleOut);
        Assert.DoesNotContain("has gone out", ConsoleOut);
    }

    [Fact]
    public void a_match_does_not_outlive_you()
    {
        Inv<Matchbook>();
        Execute("light match");
        Zork1.Library.Command.Die(new DeathException("You fall."));

        Tick(4);

        Assert.DoesNotContain("has gone out", ConsoleOut);
    }

    [Theory]
    [InlineData(6, "You have 5 matches.")]
    [InlineData(2, "You have 1 match.")]
    [InlineData(1, "You have 0 matches.")]
    public void the_matchbook_counts_what_can_be_struck(int count, string message)
    {
        Inv<Matchbook>().Count = count;

        Execute("open matchbook");

        Assert.Contains(message, ConsoleOut);
    }

    [Fact]
    public void five_matches_can_be_struck()
    {
        var match = Inv<Matchbook>();

        for (var i = 0; i < 5; i++)
        {
            Execute("light match");
            Assert.True(match.Flame);
            Execute("extinguish match");
        }

        ClearOutput();
        Execute("light match");
        Assert.Contains("run out of matches", ConsoleOut);
        Assert.False(match.Flame);
    }

    [Fact]
    public void things_weigh_five_unless_they_say_otherwise()
    {
        Assert.Equal(5, Query.Weight(Get<Screwdriver>()));
        Assert.Equal(5, Query.Weight(Get<NastyKnife>()));
        Assert.Equal(15, Query.Weight(Get<BrassLantern>()));
        Assert.Equal(2, Query.Weight(Get<Matchbook>()));
    }

    [Fact]
    public void even_a_screwdriver_is_too_much_for_the_narrow_passage()
    {
        Location = Get<DraftyRoom>();
        Inv<Screwdriver>();

        Execute("east");

        Assert.Contains("You cannot fit through this passage with that load.", ConsoleOut);
        Assert.Same(Get<DraftyRoom>(), Location);

        Get<Screwdriver>().MoveHere();
        Execute("east");

        Assert.Same(Get<TimberRoom>(), Location);
    }

    [Fact]
    public void a_full_sack_is_one_thing_to_carry()
    {
        var sack = Inv<BrownSack>();
        Get<Lunch>().Move(sack);
        Get<CloveOfGarlic>().Move(sack);

        Assert.Equal(1, Query.CCount(player));
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void more_than_seven_things_are_hard_to_hold(int held, bool taken)
    {
        Object[] things = [Get<Lunch>(), Get<CloveOfGarlic>(), Get<Matchbook>(), Get<Advertisement>(), Get<Screwdriver>(),
            Get<NastyKnife>(), Get<BlackBook>(), Get<SkeletonKey>()];

        foreach (var thing in things.Take(held))
        {
            thing.Move(player);
        }

        var figurine = Here<JadeFigurine>();
        Random.Script(1);

        Execute("take figurine");

        Assert.Equal(taken, figurine.Parent == player);
        Assert.Equal(!taken, ConsoleOut.Contains("holding too many things"));
    }

    [Fact]
    public void drop_all_drops_everything_up_the_tree()
    {
        Location = Get<UpATree>();
        var lunch = Inv<Lunch>();
        var sword = Inv<Sword>();

        Execute("drop all");

        Assert.Same(Get<ForestPath>(), lunch.Parent);
        Assert.Same(Get<ForestPath>(), sword.Parent);
    }

    [Fact]
    public void the_troll_takes_both_gifts()
    {
        Location = Get<TrollRoom>();
        var lunch = Inv<Lunch>();
        var garlic = Inv<CloveOfGarlic>();
        Random.Script(50, 50);

        Execute("give lunch and garlic to troll");

        Assert.Null(lunch.Parent);
        Assert.Null(garlic.Parent);
    }

    [Fact]
    public void take_all_goes_on_after_something_that_cannot_be_taken()
    {
        Location = Get<InfiniteWhiteRoom>();
        var coffin = Here<GoldCoffin>();
        var garlic = Here<CloveOfGarlic>();
        State.LoadMax = 20;

        Execute("take all");

        Assert.Same(Location, coffin.Parent);
        Assert.Same(player, garlic.Parent);
    }

    [Fact]
    public void dying_stops_the_rest_of_the_objects()
    {
        Location = Get<GasRoom>();
        var lunch = Inv<Lunch>();
        Location.Before<Drop>(() => Player.JigsUp("Boom."));

        Execute("drop all");

        Assert.Equal(1, State.Deaths);
        Assert.Equal(2, ConsoleOut.Split("You have died").Length);
        Assert.NotSame(Get<GasRoom>(), lunch.Parent);
    }

    [Fact]
    public void the_loud_room_ends_the_game_when_there_is_no_more_input()
    {
        Location = Get<LoudRoom>();

        Execute("look");

        Assert.True(Flags.Done);
    }

    [Fact]
    public void the_loud_room_forgets_the_rest_of_the_objects()
    {
        Location = Get<LoudRoom>();
        var bar = Get<PlatinumBar>();
        Prompt.FakeInput("echo");

        Execute("take all");

        Assert.Contains("acoustics of the room change", ConsoleOut);
        Assert.Same(Location, bar.Parent);

        Execute("take bar");
        Assert.Same(player, bar.Parent);
    }

    private static void Tick(int times)
    {
        for (var i = 0; i < times; i++)
        {
            Clock.Run(true);
        }
    }
}
