using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class RainbowTests : BaseTestFixture
{
    public RainbowTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
    }

    [Fact]
    public void the_falls_show_a_rainbow_over_the_west_side()
    {
        Location = Get<AragainFalls>();

        Execute("look");

        Assert.Contains("beautiful rainbow can be seen over the falls and to the west", ConsoleOut);
        Assert.DoesNotContain("solid rainbow", ConsoleOut);
        Assert.False(Flags.Rainbow);
        Assert.Equal("rainbow", Get<Rainbow>().Name);
    }

    [Fact]
    public void the_pot_is_hidden_at_the_end()
    {
        var pot = Get<PotOfGold>();
        Location = Get<EndOfRainbow>();

        Execute("look");

        Assert.Contains("narrow path continues to the southwest", ConsoleOut);
        Assert.DoesNotContain("pot of gold", ConsoleOut);
        Assert.True(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);

        ClearOutput();
        Execute("take pot");

        Assert.Contains("can't see any", ConsoleOut);
        Assert.True(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);
    }

    [Theory]
    [InlineData("wave sceptre")]
    [InlineData("raise sceptre")]
    public void the_sceptre_at_the_end_makes_the_rainbow_solid_and_reveals_the_pot(string command)
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<EndOfRainbow>();

        Execute(command);

        Assert.Contains("become solid and, I venture, walkable", ConsoleOut);
        Assert.Contains("shimmering pot of gold appears", ConsoleOut);
        Assert.True(Flags.Rainbow);
        Assert.False(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);

        ClearOutput();
        Execute("look");

        Assert.Contains("At the end of the rainbow is a pot of gold.", ConsoleOut);
    }

    [Fact]
    public void waving_at_the_falls_solidifies_the_rainbow_and_reveals_the_pot_quietly()
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<AragainFalls>();

        Execute("wave sceptre");

        Assert.Contains("stairs and bannister", ConsoleOut);
        Assert.DoesNotContain("shimmering pot of gold", ConsoleOut);
        Assert.True(Flags.Rainbow);
        Assert.False(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);

        ClearOutput();
        Execute("look");

        Assert.Contains("A solid rainbow spans the falls.", ConsoleOut);
    }

    [Theory]
    [InlineData("wave sceptre")]
    [InlineData("raise sceptre")]
    public void the_sceptre_on_the_ground_is_taken_before_it_is_raised(string command)
    {
        var sceptre = Get<Sceptre>();
        var falls = Get<AragainFalls>();
        sceptre.Move(falls);
        Location = falls;

        Execute(command);

        Assert.Contains("(Taken)", ConsoleOut);
        Assert.Contains("become solid", ConsoleOut);
        Assert.True(Flags.Rainbow);
        Assert.False(Get<PotOfGold>().Concealed);
        Assert.Same(player, sceptre.Parent);
    }

    [Fact]
    public void waving_again_makes_the_rainbow_ordinary_and_leaves_the_pot()
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<EndOfRainbow>();
        Execute("wave sceptre");
        ClearOutput();

        Execute("wave sceptre");

        Assert.Contains("somewhat run-of-the-mill", ConsoleOut);
        Assert.False(Flags.Rainbow);
        Assert.False(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);

        ClearOutput();
        Execute("look");

        Assert.Contains("At the end of the rainbow is a pot of gold.", ConsoleOut);
    }

    [Fact]
    public void the_rainbow_can_be_solidified_again_without_announcing_the_pot()
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<EndOfRainbow>();
        Execute("wave sceptre");
        Execute("wave sceptre");
        ClearOutput();

        Execute("wave sceptre");

        Assert.Contains("become solid", ConsoleOut);
        Assert.DoesNotContain("shimmering pot of gold", ConsoleOut);
        Assert.True(Flags.Rainbow);
        Assert.False(pot.Concealed);
        Assert.Same(Get<EndOfRainbow>(), pot.Parent);
    }

    [Fact]
    public void the_rainbow_still_toggles_after_the_pot_is_taken()
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<EndOfRainbow>();
        Execute("wave sceptre");
        Execute("take pot");
        Execute("wave sceptre");
        ClearOutput();

        Execute("raise sceptre");

        Assert.Contains("become solid", ConsoleOut);
        Assert.DoesNotContain("shimmering pot of gold", ConsoleOut);
        Assert.True(Flags.Rainbow);
        Assert.Same(player, pot.Parent);
        Assert.Equal(10, State.Score);
    }

    [Fact]
    public void waving_away_from_the_rainbow_is_only_a_light_show()
    {
        HoldingTheSceptre<Shore>();

        Execute("wave sceptre");

        Assert.Contains("dazzling display of color", ConsoleOut);
        Assert.False(Flags.Rainbow);
        Assert.True(Get<PotOfGold>().Concealed);

        Flags.Rainbow = true;
        ClearOutput();
        Execute("raise sceptre");

        Assert.Contains("dazzling display of color", ConsoleOut);
        Assert.True(Flags.Rainbow);
    }

    [Fact]
    public void waving_on_the_rainbow_drops_you()
    {
        var sceptre = HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        Execute("up");
        ClearOutput();
        Zork1.Library.Utilities.Random.Script(0);

        Execute("wave sceptre");

        Assert.Contains("structural integrity of the rainbow", ConsoleOut);
        Assert.Contains("You have died", ConsoleOut);
        Assert.Contains("another chance", ConsoleOut);
        Assert.False(Flags.Rainbow);
        Assert.Equal(-10, State.Score);
        Assert.Equal(1, State.Deaths);
        Assert.Same(Get<Forest1>(), Location);
        Assert.NotSame(player, sceptre.Parent);
    }

    [Theory]
    [InlineData("cross rainbow")]
    [InlineData("enter rainbow")]
    public void water_vapor_will_not_hold_you(string command)
    {
        Location = Get<AragainFalls>();

        Execute(command);

        Assert.Contains("Can you walk on water vapor?", ConsoleOut);
        Assert.Same(Get<AragainFalls>(), Location);
        Assert.False(Flags.Rainbow);
    }

    [Fact]
    public void the_canyon_view_is_too_far_away_to_cross()
    {
        Location = Get<CanyonView>();
        Flags.Rainbow = true;

        Execute("cross rainbow");

        Assert.Contains("From here?!?", ConsoleOut);
        Assert.Same(Get<CanyonView>(), Location);
        Assert.True(Flags.Rainbow);
    }

    [Theory]
    [InlineData("cross rainbow")]
    [InlineData("enter rainbow")]
    public void crossing_a_solid_rainbow_lands_at_the_far_end(string command)
    {
        HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        ClearOutput();

        Execute(command);

        Assert.Same(Get<EndOfRainbow>(), Location);
        Assert.Contains("At the end of the rainbow is a pot of gold.", ConsoleOut);
        Assert.True(Flags.Rainbow);

        ClearOutput();
        Execute(command);

        Assert.Same(Get<AragainFalls>(), Location);
        Assert.Contains("A solid rainbow spans the falls.", ConsoleOut);
    }

    [Fact]
    public void on_the_span_you_have_to_say_which_way()
    {
        HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        Execute("up");
        ClearOutput();

        Execute("cross rainbow");

        Assert.Contains("You'll have to say which way...", ConsoleOut);
        Assert.Same(Get<OnTheRainbow>(), Location);
        Assert.True(Flags.Rainbow);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("west")]
    [InlineData("climb rainbow")]
    [InlineData("climb up rainbow")]
    public void the_falls_have_no_span_until_the_rainbow_is_solid(string command)
    {
        Location = Get<AragainFalls>();

        Execute(command);

        Assert.Contains("You can't go that way.", ConsoleOut);
        Assert.DoesNotContain("450 feet", ConsoleOut);
        Assert.Same(Get<AragainFalls>(), Location);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("west")]
    [InlineData("climb rainbow")]
    [InlineData("climb up rainbow")]
    public void up_and_west_from_the_falls_walk_onto_the_rainbow(string command)
    {
        HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        ClearOutput();

        Execute(command);

        Assert.Same(Get<OnTheRainbow>(), Location);
        Assert.Contains("walk on a rainbow", ConsoleOut);
        Assert.True(Flags.Rainbow);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("east")]
    [InlineData("northeast")]
    [InlineData("climb rainbow")]
    public void the_end_has_no_span_until_the_rainbow_is_solid(string command)
    {
        Location = Get<EndOfRainbow>();

        Execute(command);

        Assert.Contains("You can't go that way.", ConsoleOut);
        Assert.Same(Get<EndOfRainbow>(), Location);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("east")]
    [InlineData("northeast")]
    [InlineData("climb up rainbow")]
    public void the_end_of_a_solid_rainbow_lets_you_walk_onto_it(string command)
    {
        HoldingTheSceptre<EndOfRainbow>();
        Execute("wave sceptre");
        ClearOutput();

        Execute(command);

        Assert.Same(Get<OnTheRainbow>(), Location);
        Assert.Contains("On the Rainbow", ConsoleOut);
        Assert.True(Flags.Rainbow);
    }

    [Fact]
    public void the_span_runs_west_to_the_end_and_east_to_the_falls()
    {
        HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        Execute("up");
        ClearOutput();

        Execute("west");

        Assert.Same(Get<EndOfRainbow>(), Location);

        Execute("up");
        ClearOutput();
        Execute("east");

        Assert.Same(Get<AragainFalls>(), Location);
        Assert.True(Flags.Rainbow);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("climb down rainbow")]
    public void down_from_the_falls_is_a_long_way(string command)
    {
        Location = Get<AragainFalls>();

        Execute(command);

        Assert.Contains("It's a long way...", ConsoleOut);
        Assert.DoesNotContain("450 feet", ConsoleOut);
        Assert.Same(Get<AragainFalls>(), Location);
    }

    [Fact]
    public void climbing_from_the_canyon_does_not_take_you_down_the_cliff()
    {
        Location = Get<CanyonView>();

        Execute("climb rainbow");

        Assert.Contains("The rainbow doesn't lead upward.", ConsoleOut);
        Assert.DoesNotContain("Rocky Ledge", ConsoleOut);
        Assert.Same(Get<CanyonView>(), Location);
    }

    [Fact]
    public void the_paths_around_the_falls_stay_open()
    {
        Location = Get<AragainFalls>();
        Flags.Rainbow = true;

        Execute("north");

        Assert.Same(Get<Shore>(), Location);

        Location = Get<EndOfRainbow>();
        ClearOutput();
        Execute("southwest");

        Assert.Same(Get<CanyonBottom>(), Location);
        Assert.True(Flags.Rainbow);
    }

    [Fact]
    public void the_river_flows_under_the_rainbow()
    {
        Location = Get<AragainFalls>();

        Execute("look under rainbow");

        Assert.Contains("The Frigid River flows under the rainbow.", ConsoleOut);

        Location = Get<CanyonView>();
        ClearOutput();
        Execute("look under rainbow");

        Assert.Contains("The Frigid River flows under the rainbow.", ConsoleOut);
    }

    [Fact]
    public void there_is_nothing_special_about_the_rainbow()
    {
        Location = Get<AragainFalls>();

        Execute("examine rainbow");

        Assert.Contains("There's nothing special about the rainbow.", ConsoleOut);
        Assert.DoesNotContain("rainbox", ConsoleOut);
    }

    [Fact]
    public void things_left_on_the_rainbow_vanish_when_it_dissolves()
    {
        var leaflet = Inv<Advertisement>();
        HoldingTheSceptre<AragainFalls>();
        Execute("wave sceptre");
        Execute("up");
        Execute("drop leaflet");
        Assert.Same(Get<OnTheRainbow>(), leaflet.Parent);
        Execute("east");
        ClearOutput();

        Execute("wave sceptre");

        Assert.Contains("run-of-the-mill", ConsoleOut);
        Assert.False(Flags.Rainbow);
        Assert.Null(leaflet.Parent);
        Assert.Same(Get<AragainFalls>(), Location);
        Assert.DoesNotContain(leaflet, Get<OnTheRainbow>().Children);
    }

    [Fact]
    public void the_pot_can_be_taken()
    {
        var pot = Get<PotOfGold>();
        HoldingTheSceptre<EndOfRainbow>();
        Execute("wave sceptre");
        ClearOutput();

        Execute("take pot");

        Assert.Contains("Taken.", ConsoleOut);
        Assert.Same(player, pot.Parent);
        Assert.Equal(0, pot.TakeValue);
        Assert.Equal(10, State.Score);
        Assert.Equal(10, pot.TrophyValue);
        Assert.False(pot.Sacred);
    }

    [Fact]
    public void the_thief_can_reach_the_end_of_the_rainbow()
    {
        var route = Thief.PatrolRoute();

        Assert.False(Get<EndOfRainbow>().Sacred);
        Assert.Contains(Get<EndOfRainbow>(), route);
        Assert.True(Get<AragainFalls>().Sacred);
        Assert.True(Get<OnTheRainbow>().Sacred);
        Assert.DoesNotContain(Get<AragainFalls>(), route);
        Assert.DoesNotContain(Get<OnTheRainbow>(), route);
    }

    private Sceptre HoldingTheSceptre<T>() where T : Room
    {
        Location = Get<T>();
        return Inv<Sceptre>();
    }
}
