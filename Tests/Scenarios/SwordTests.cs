using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class SwordTests : BaseTestFixture
{
    public SwordTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Theory]
    [InlineData(0, "special about the sword")]
    [InlineData(1, "Your sword is glowing with a faint blue glow.")]
    [InlineData(2, "Your sword is glowing very brightly.")]
    public void examining_it_shows_how_near_danger_is(int level, string message)
    {
        Inv<Sword>().VillainNear = level;

        Execute("examine sword");

        Assert.Contains(message, ConsoleOut);
    }

    [Fact]
    public void it_glows_more_as_you_near_the_troll()
    {
        var sword = Inv<Sword>();

        Location = Get<Cellar>();
        Clock.Run(true);
        Assert.Equal(1, sword.VillainNear);
        Assert.Contains("faint blue glow", ConsoleOut);

        ClearOutput();
        Location = Get<TrollRoom>();
        Clock.Run(true);
        Assert.Equal(2, sword.VillainNear);
        Assert.Contains("begun to glow very brightly", ConsoleOut);

        ClearOutput();
        Location = Get<Kitchen>();
        Clock.Run(true);
        Assert.Equal(0, sword.VillainNear);
        Assert.Contains("no longer glowing", ConsoleOut);
    }

    [Fact]
    public void it_does_not_give_away_a_hidden_thief()
    {
        var sword = Inv<Sword>();
        Location = Get<EgyptianRoom>();
        var thief = Here<Thief>();
        thief.Concealed = true;

        Clock.Run(true);
        Assert.Equal(0, sword.VillainNear);

        thief.Concealed = false;
        Clock.Run(true);
        Assert.Equal(2, sword.VillainNear);
    }

    [Fact]
    public void it_glows_again_when_picked_up_after_a_death()
    {
        var sword = Get<Sword>();
        Zork1.Library.Command.Die(new DeathException("You fall."));

        Location = Get<LivingRoom>();
        sword.MoveHere();
        Execute("take sword");
        Location = Get<TrollRoom>();
        ClearOutput();
        Clock.Run(true);

        Assert.Equal(2, sword.VillainNear);
        Assert.Contains("glow", ConsoleOut);
    }

    [Fact]
    public void it_pulses_when_you_take_the_rusty_knife()
    {
        Here<RustyKnife>();
        Execute("take rusty knife");
        Assert.DoesNotContain("blinding blue light", ConsoleOut);

        Here<RustyKnife>();
        Inv<Sword>();
        ClearOutput();
        Execute("take rusty knife");

        Assert.Contains("blinding blue light", ConsoleOut);
        Assert.Same(player, Get<RustyKnife>().Parent);
    }

    [Theory]
    [InlineData("attack troll with rusty knife")]
    [InlineData("swing rusty knife at troll")]
    public void attacking_with_the_rusty_knife_kills_you(string command)
    {
        Location = Get<TrollRoom>();
        var knife = Inv<RustyKnife>();

        Execute(command);

        Assert.Contains("savagely slits your throat", ConsoleOut);
        Assert.Equal(1, State.Deaths);
        Assert.Null(knife.Parent);
        Assert.Same(Get<TrollRoom>(), Get<Troll>().Parent);
    }

    [Fact]
    public void the_bat_grabs_you_on_every_visit_without_garlic()
    {
        Get<BatRoom>().Visited = true;
        Location = Get<SqueakyRoom>();

        Execute("north");

        Assert.Contains("The bat grabs you", ConsoleOut);
        Assert.Contains(Location, CoalMine.CoalMineRooms.List);
        Assert.Same(Location, player.Parent);
    }

    [Fact]
    public void garlic_keeps_the_bat_away()
    {
        Inv<CloveOfGarlic>();
        Location = Get<SqueakyRoom>();

        Execute("north");

        Assert.Same(Get<BatRoom>(), Location);
        Assert.Contains("holding his nose", ConsoleOut);
    }
}
