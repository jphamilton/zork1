using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class CoalMineTests : BaseTestFixture
{
    public CoalMineTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Theory]
    [InlineData(typeof(Torch))]
    [InlineData(typeof(PairOfCandles))]
    public void walking_into_the_gas_with_a_flame_explodes(Type type)
    {
        Location = Get<SmellyRoom>();
        var flame = Objects.All.Single(x => x.GetType() == type);
        flame.Move(player);

        Execute("down");

        Assert.Contains("I would have thought twice about carrying flaming objects", ConsoleOut);
        Assert.Contains("BOOOOOOOOOOOM", ConsoleOut);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void striking_a_match_in_the_gas_explodes()
    {
        Location = Get<GasRoom>();
        Inv<Matchbook>();

        Execute("light match");

        Assert.Contains("How sad for an aspiring adventurer to light a matchbook", ConsoleOut);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void the_lamp_is_safe_in_the_gas()
    {
        Location = Get<SmellyRoom>();
        Inv<BrassLantern>();
        Execute("light lamp");

        Execute("down");
        Execute("take bracelet");
        Execute("up");

        Assert.Equal(0, State.Deaths);
        Assert.Same(player, Get<SapphireEncrustedBraclet>().Parent);
        Assert.Same(Get<SmellyRoom>(), Location);
    }

    [Fact]
    public void the_basket_carries_things_down_the_shaft()
    {
        Location = Get<ShaftRoom>();
        var coal = Inv<PileOfCoal>();

        Execute("put coal in basket");
        Execute("lower basket");

        Assert.Contains("lowered to the bottom", ConsoleOut);
        Assert.Same(Get<DraftyRoom>(), Get<Basket1>().Parent);
        Assert.Same(Get<ShaftRoom>(), Get<Basket2>().Parent);

        Location = Get<DraftyRoom>();
        Execute("take coal");

        Assert.Same(player, coal.Parent);
    }

    [Fact]
    public void the_machine_makes_a_diamond_from_coal()
    {
        Location = Get<MachineRoom>();
        Inv<PileOfCoal>();
        Inv<Screwdriver>();
        var machine = Get<Machine>();

        Execute("open lid");
        Execute("put coal in machine");
        Execute("close lid");
        Execute("turn switch with screwdriver");

        Assert.Contains("comes to life", ConsoleOut);
        Assert.Null(Get<PileOfCoal>().Parent);
        Assert.Same(machine, Get<HugeDiamond>().Parent);

        ClearOutput();
        Execute("open lid");
        Assert.Contains("huge diamond", ConsoleOut);
        Execute("take diamond");
        Assert.Same(player, Get<HugeDiamond>().Parent);
    }

    [Fact]
    public void the_machine_ruins_anything_else()
    {
        Location = Get<MachineRoom>();
        var machine = Get<Machine>();
        var lunch = Get<Lunch>();
        lunch.Move(machine);
        Inv<Screwdriver>();

        Execute("turn switch with screwdriver");

        Assert.Null(lunch.Parent);
        Assert.Same(machine, Get<VitreousSlag>().Parent);
    }

    [Fact]
    public void the_machine_needs_a_closed_lid_and_the_right_tool()
    {
        Location = Get<MachineRoom>();
        Inv<Wrench>();
        Inv<Screwdriver>();

        Execute("turn switch with wrench");
        Assert.Contains("won't do", ConsoleOut);

        ClearOutput();
        Get<Machine>().Open = true;
        Execute("turn switch with screwdriver");
        Assert.Contains("doesn't seem to want to do anything", ConsoleOut);
    }
}
