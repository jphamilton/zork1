using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class ExorcismTests : BaseTestFixture
{
    public ExorcismTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Location = Get<EntranceToHades>();
        State.Lit = true;
        Inv<BrassBell>();
        Inv<BlackBook>();
        Inv<PairOfCandles>();
        Inv<Matchbook>();
    }

    [Fact]
    public void spirits_bar_the_gate()
    {
        Assert.Contains("barred by evil spirits", Location.Describe());

        Turn("south");
        Assert.Contains("invisible force", ConsoleOut);
        Assert.Same(Get<EntranceToHades>(), Location);

        Assert.Contains("You must perform the ceremony.", Again("exorcise ghosts"));
    }

    [Fact]
    public void bell_candles_and_book_banish_the_spirits()
    {
        Turn("ring bell");
        Assert.Contains("becomes red hot", ConsoleOut);
        Assert.Contains("the candles drop to the ground", ConsoleOut);
        Assert.Same(Location, Get<RedHotBell>().Parent);
        Assert.Null(Get<BrassBell>().Parent);
        Assert.False(Get<PairOfCandles>().Light);

        Turn("take candles");
        Turn("light match");
        Turn("light candles with match");
        Assert.Contains("The flames flicker wildly", ConsoleOut);

        Turn("read book");
        Assert.Contains("Begone, fiends!", ConsoleOut);
        Assert.True(Flags.LLD);
        Assert.Null(Get<NumberOfGhosts>().Parent);
        Assert.DoesNotContain("evil spirits", Location.Describe());

        Turn("south");
        Assert.Same(Get<LandOfTheDead>(), Location);
    }

    [Fact]
    public void the_ceremony_fails_if_you_wait_too_long()
    {
        Turn("ring bell");

        for (var i = 0; i < 6; i++)
        {
            Turn("look");
        }

        Assert.Contains("The tension of this ceremony is broken", ConsoleOut);

        Turn("take candles");
        Turn("light match");
        Turn("light candles with match");
        Turn("read book");

        Assert.False(Flags.LLD);
        Assert.Contains("Commandment", ConsoleOut);
    }

    [Fact]
    public void lit_candles_somewhere_else_do_not_impress_the_spirits()
    {
        Turn("ring bell");
        Location = Get<Temple>();
        var candles = Inv<PairOfCandles>();
        candles.Flame = true;

        for (var i = 0; i < 8; i++)
        {
            Clock.Run(true);
        }

        Assert.False(Flags.ExorcismCandle);
        Assert.False(Flags.ExorcismBell);
    }

    [Fact]
    public void the_hot_bell_cannot_be_rung_or_taken()
    {
        Turn("ring bell");
        ClearOutput();

        Turn("take bell");
        Assert.Contains("very hot and cannot be taken", ConsoleOut);

        ClearOutput();
        Turn("ring bell");
        Assert.Contains("too hot to reach", ConsoleOut);
        Assert.DoesNotContain("becomes red hot", ConsoleOut);
    }

    [Fact]
    public void the_bell_cools_after_twenty_turns()
    {
        Turn("ring bell");

        for (var i = 0; i < 21; i++)
        {
            Clock.Run(true);
        }

        Assert.Contains("The bell appears to have cooled down.", ConsoleOut);
        Assert.Same(Location, Get<BrassBell>().Parent);
        Assert.Null(Get<RedHotBell>().Parent);
    }

    [Fact]
    public void water_cools_the_bell_for_good()
    {
        Turn("ring bell");
        var bottle = Inv<GlassBottle>();
        bottle.Open = true;
        Get<QuantityOfWater>().Move(bottle);

        Execute("pour water on bell");
        Assert.Contains("The water cools the bell", ConsoleOut);

        Get<BrassBell>().Move(player);

        for (var i = 0; i < 25; i++)
        {
            Clock.Run(true);
        }

        Assert.Same(player, Get<BrassBell>().Parent);
    }

    private string Again(string command)
    {
        ClearOutput();
        Turn(command);
        return ConsoleOut;
    }
}
