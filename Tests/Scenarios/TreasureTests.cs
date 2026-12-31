using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class TreasureTests : BaseTestFixture
{
    public TreasureTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Fact]
    public void you_cannot_open_the_egg_yourself()
    {
        var egg = Inv<JeweledEgg>();

        Execute("open egg");

        Assert.Contains("neither the tools nor the expertise", ConsoleOut);
        Assert.Same(player, egg.Parent);
        Assert.False(egg.Open);
    }

    [Fact]
    public void forcing_the_egg_ruins_it_and_the_canary()
    {
        var egg = Inv<JeweledEgg>();
        Inv<Screwdriver>();

        Execute("open egg with screwdriver");

        Assert.Contains("seriously compromised its esthetic appeal", ConsoleOut);
        Assert.Null(egg.Parent);
        Assert.Same(player, Get<BrokenEgg>().Parent);
        Assert.Same(Get<BrokenEgg>(), Get<BrokenCanary>().Parent);
    }

    [Fact]
    public void dropping_the_nest_from_the_tree_breaks_the_egg()
    {
        Location = Get<UpATree>();
        Get<BirdsNest>().Move(player);

        Execute("drop nest");

        Assert.Contains("the egg spills out of it, seriously damaged", ConsoleOut);
        Assert.Same(Get<ForestPath>(), Get<BrokenEgg>().Parent);
        Assert.Null(Get<JeweledEgg>().Parent);
    }

    [Fact]
    public void the_thief_opens_the_egg_unharmed()
    {
        var thief = Get<Thief>();
        thief.Move(Get<TreasureRoom>());
        thief.Concealed = true;
        var egg = Get<JeweledEgg>();
        egg.Move(thief);
        Clock.Queue<Thief>();

        Clock.Run(true);

        Assert.Same(Get<TreasureRoom>(), egg.Parent);
        Assert.True(egg.Open);
        Assert.Same(egg, Get<GoldenCanary>().Parent);
    }

    [Theory]
    [InlineData(typeof(Forest1), typeof(Forest1))]
    [InlineData(typeof(UpATree), typeof(ForestPath))]
    public void the_canary_sings_for_a_bauble_once(Type where, Type lands)
    {
        Location = (Room)Objects.All.Single(x => x.GetType() == where);
        Inv<GoldenCanary>();

        Execute("wind up canary");
        Assert.Contains("a beautiful brass bauble drops", ConsoleOut);
        Assert.IsType(lands, Get<BrassBauble>().Parent);

        ClearOutput();
        Execute("wind canary");
        Assert.Contains("chirps blithely", ConsoleOut);
    }

    [Fact]
    public void the_canary_does_nothing_special_indoors()
    {
        Location = Get<Kitchen>();
        Inv<GoldenCanary>();

        Execute("wind canary");

        Assert.Contains("chirps blithely", ConsoleOut);
        Assert.False(Flags.SingSong);
        Assert.Null(Get<BrassBauble>().Parent);
    }

    [Fact]
    public void the_coffin_only_leaves_the_temple_by_prayer()
    {
        Location = Get<Altar>();
        var coffin = Inv<GoldCoffin>();

        Execute("down");
        Assert.Contains("You haven't a prayer of getting the coffin down there.", ConsoleOut);
        Assert.Same(Get<Altar>(), Location);

        Execute("pray");
        Assert.Same(Get<Forest1>(), Location);
        Assert.Same(player, coffin.Parent);
    }

    [Fact]
    public void prayer_elsewhere_is_not_answered()
    {
        Location = Get<Temple>();

        Execute("pray");

        Assert.Contains("your prayers may be answered", ConsoleOut);
        Assert.Same(Get<Temple>(), Location);
    }

    [Fact]
    public void digging_uncovers_the_scarab_and_then_buries_you()
    {
        Location = Get<SandyCave>();
        Inv<Shovel>();
        var scarab = Get<Scarab>();

        Execute("dig in sand with shovel");
        Assert.Contains("digging a hole here", ConsoleOut);
        Execute("dig in sand with shovel");
        Assert.True(scarab.Concealed);

        ClearOutput();
        Execute("dig in sand with shovel");
        Assert.Contains("You can see a scarab here in the sand.", ConsoleOut);
        Assert.False(scarab.Concealed);

        ClearOutput();
        Execute("dig in sand with shovel");
        Assert.Contains("The hole collapses, smothering you.", ConsoleOut);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void the_rope_leads_down_from_the_dome()
    {
        Location = Get<DomeRoom>();
        var rope = Inv<Rope>();

        Execute("down");
        Assert.Contains("fracturing many bones", ConsoleOut);

        Execute("tie rope to railing");
        Assert.True(Flags.Dome);
        Assert.Same(Location, rope.Parent);
        Assert.Contains("Hanging down from the railing is a rope", Location.Describe());

        ClearOutput();
        Execute("take rope");
        Assert.Contains("The rope is tied to the railing.", ConsoleOut);

        Execute("down");
        Assert.Same(Get<TorchRoom>(), Location);
        Assert.Contains("A piece of rope descends", Location.Describe());

        ClearOutput();
        Execute("up");
        Assert.Contains("You cannot reach the rope.", ConsoleOut);
    }

    [Fact]
    public void untying_the_rope_closes_the_way_down()
    {
        Location = Get<DomeRoom>();
        Inv<Rope>();
        Execute("tie rope to railing");

        Execute("untie rope");
        Execute("down");

        Assert.False(Flags.Dome);
        Assert.Same(Get<DomeRoom>(), Location);
    }

    [Fact]
    public void jumping_from_the_dome_is_fatal()
    {
        Location = Get<DomeRoom>();

        Execute("jump");

        Assert.Contains("the leap you attempted has done you in", ConsoleOut);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void throwing_the_lamp_breaks_it()
    {
        Location = Get<Cellar>();
        var lamp = Inv<BrassLantern>();
        Execute("light lamp");

        Execute("throw lamp");

        Assert.Contains("The lamp has smashed into the floor", ConsoleOut);
        Assert.Null(lamp.Parent);
        Assert.Same(Location, Get<BrokenLantern>().Parent);
    }

    [Fact]
    public void the_lamp_goes_on_and_off()
    {
        Flags.AlwaysLit = false;
        Location = Get<Cellar>();
        var lamp = Inv<BrassLantern>();

        Turn("light lamp");
        Assert.True(lamp.Light);
        Assert.Contains("Cellar", ConsoleOut);

        Turn("turn off lamp");
        Assert.False(lamp.Light);
        Assert.Contains("It is now pitch black.", ConsoleOut);
    }

    [Fact]
    public void candles_need_something_burning()
    {
        var candles = Inv<PairOfCandles>();
        Execute("extinguish candles");
        Assert.False(candles.Light);

        Inv<Lunch>();
        Execute("light candles with lunch");
        Assert.False(candles.Light);

        Inv<Matchbook>();
        Execute("light match");
        Execute("light candles with match");
        Assert.True(candles.Light);
        Assert.True(Clock.IsRunning(candles));
    }

    [Fact]
    public void the_torch_vaporizes_the_candles()
    {
        var candles = Inv<PairOfCandles>();
        Inv<Torch>();
        Execute("extinguish candles");

        Execute("light candles with torch");

        Assert.Contains("the candles are vaporized", ConsoleOut);
        Assert.Null(candles.Parent);
    }
}
