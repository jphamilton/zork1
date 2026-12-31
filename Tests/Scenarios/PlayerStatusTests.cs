using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class PlayerStatusTests : BaseTestFixture
{
    public PlayerStatusTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
    }

    [Theory]
    [InlineData(-10, "Beginner")]
    [InlineData(25, "Beginner")]
    [InlineData(26, "Amateur Adventurer")]
    [InlineData(51, "Novice Adventurer")]
    [InlineData(101, "Junior Adventurer")]
    [InlineData(201, "Adventurer")]
    [InlineData(301, "Master")]
    [InlineData(331, "Wizard")]
    [InlineData(349, "Wizard")]
    [InlineData(350, "Master Adventurer")]
    public void score_ranks(int score, string rank)
    {
        State.Score = score;

        Execute("score");

        Assert.Contains($"Your score is {score} (total of 350 points), in 0 moves.", ConsoleOut);
        Assert.Contains($"This score gives you the rank of {rank}.", ConsoleOut);
    }

    [Fact]
    public void again_repeats_the_last_command()
    {
        Location = Get<WestOfHouse>();

        Turn("north");
        Turn("g");

        Assert.Same(Get<ForestPath>(), Location);
    }

    [Fact]
    public void again_repeats_the_command_before_an_again()
    {
        Location = Get<WestOfHouse>();

        Turn("north");
        Turn("again");
        Turn("again");

        Assert.Same(Get<Clearing1>(), Location);
    }

    [Fact]
    public void again_has_nothing_to_repeat_at_first()
    {
        Turn("again");

        Assert.Contains("pardon", ConsoleOut);
    }

    [Fact]
    public void waiting_passes_three_turns()
    {
        Turn("wait");

        Assert.Contains("Time passes...", ConsoleOut);
        Assert.Equal(3, State.Moves);

        Turn("look");
        Assert.Equal(4, State.Moves);
    }

    [Fact]
    public void waiting_ends_early_when_something_happens()
    {
        var happened = false;
        Clock.Queue(() => happened = true, 0);

        Turn("wait");

        Assert.True(happened);
        Assert.Equal(1, State.Moves);
    }

    [Theory]
    [InlineData(0, "You are in perfect health.", "strong enough to take several wounds")]
    [InlineData(-1, "You have a light wound, which will be cured after 30 moves.", "You can survive one serious wound.")]
    [InlineData(-2, "You have a serious wound, which will be cured after 60 moves.", "You can be killed by a serious wound.")]
    [InlineData(-3, "You have several wounds, which will be cured after 90 moves.", "You can be killed by one more light wound.")]
    public void diagnose_describes_your_wounds(int strength, string wounds, string left)
    {
        // a middling score gives a strength of four
        State.Score = 140;
        player.Strength = strength;

        if (strength < 0)
        {
            Clock.Queue<HealFunction>(30);
        }

        Execute("diagnose");

        Assert.Contains(wounds, ConsoleOut);
        Assert.Contains(left, ConsoleOut);
        Assert.DoesNotContain("You have been killed", ConsoleOut);
    }

    [Theory]
    [InlineData(1, "You have been killed once.")]
    [InlineData(2, "You have been killed twice.")]
    public void diagnose_counts_your_deaths(int deaths, string message)
    {
        State.Deaths = deaths;

        Execute("diagnose");

        Assert.Contains(message, ConsoleOut);
    }

    [Fact]
    public void wounds_heal_one_at_a_time()
    {
        player.Strength = -2;
        State.LoadMax = 80;
        Clock.Queue<HealFunction>(30);

        Tick(31);
        Assert.Equal(-1, player.Strength);
        Assert.Equal(90, State.LoadMax);

        Tick(31);
        Assert.Equal(0, player.Strength);
        Assert.Equal(100, State.LoadMax);

        ClearOutput();
        Execute("diagnose");
        Assert.Contains("perfect health", ConsoleOut);
    }

    private static void Tick(int times)
    {
        for (var i = 0; i < times; i++)
        {
            Clock.Run(true);
        }
    }
}
