using Zork1.Library;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class DeathTests : BaseTestFixture
{
    [Fact]
    public void first_death_costs_ten_points_and_returns_you_to_the_forest()
    {
        State.Score = 30;
        Location = Get<Kitchen>();

        var lantern = Get<BrassLantern>();
        lantern.Move(player);
        lantern.On = true;
        lantern.Light = true;

        var sword = Get<Sword>();
        sword.VillainNear = 2;
        Get<TrapDoor>().Visited = true;

        Die();

        Assert.Equal(20, State.Score);
        Assert.Equal(1, State.Deaths);
        Assert.False(Flags.Done);
        Assert.False(Flags.Dead);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Same(Get<Adventurer>(), player);
        Assert.Same(Get<LivingRoom>(), lantern.Parent);
        Assert.False(lantern.On);
        Assert.False(lantern.Light);
        Assert.Equal(0, sword.VillainNear);
        Assert.False(Get<TrapDoor>().Visited);
        Assert.Contains("You have died", ConsoleOut);
        Assert.Contains("another chance", ConsoleOut);
        Assert.DoesNotContain("Bad luck, huh?", ConsoleOut);
    }

    [Fact]
    public void unlucky_death_adds_a_remark()
    {
        Flags.Lucky = false;

        Die();

        Assert.Contains("Bad luck, huh?", ConsoleOut);
    }

    [Fact]
    public void death_in_a_boat_on_shore_still_reaches_the_forest()
    {
        var kitchen = Get<Kitchen>();
        var boat = Get<MagicBoat>();
        boat.Move(kitchen);
        player.Move(boat);

        Die();

        Assert.Same(Get<Forest1>(), Location);
        Assert.Same(kitchen, boat.Parent);
        Assert.DoesNotContain(player, boat.Children);
        Assert.DoesNotContain("can't go there in a magic boat", ConsoleOut);
    }

    [Fact]
    public void death_after_visiting_the_altar_leaves_you_a_spirit_at_the_gates()
    {
        Get<Altar>().Visited = true;
        Location = Get<Temple>();

        Die();

        Assert.True(Flags.Dead);
        Assert.True(Flags.AlwaysLit);
        Assert.True(Flags.Troll);
        Assert.Equal(1, State.Deaths);
        Assert.False(Flags.Done);
        Assert.Same(Get<Spirit>(), player);
        Assert.Same(Get<EntranceToHades>(), Location);
        Assert.Contains("gates of Hell", ConsoleOut);
    }

    [Fact]
    public void dying_as_a_spirit_still_costs_you_your_belongings()
    {
        Get<Altar>().Visited = true;
        Location = Get<Temple>();
        var body = player;
        var lantern = Inv<BrassLantern>();
        var coffin = Inv<GoldCoffin>();
        var lunch = Inv<Lunch>();
        var skull = Inv<CrystalSkull>();

        Die();

        Assert.Same(Get<Spirit>(), player);
        Assert.Same(Get<LivingRoom>(), lantern.Parent);
        Assert.Same(Get<EgyptianRoom>(), coffin.Parent);
        Assert.IsAssignableFrom<AboveGround>(lunch.Parent);
        Assert.False(((Room)skull.Parent).Light);

        Location = Get<Altar>();
        Execute("pray");

        Assert.Same(body, player);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Empty(player.Children);
    }

    [Fact]
    public void third_death_ends_the_game()
    {
        State.Score = 40;
        Location = Get<Kitchen>();

        Die();
        Die();

        Assert.Equal(2, State.Deaths);
        Assert.False(Flags.Done);
        Assert.Same(Get<Forest1>(), Location);

        Location = Get<Kitchen>();
        ClearOutput();
        Die();

        Assert.Equal(2, State.Deaths);
        Assert.Equal(10, State.Score);
        Assert.True(Flags.Done);
        Assert.Same(Get<Kitchen>(), Location);
        Assert.Same(Get<Adventurer>(), player);
        Assert.Contains("suicidal maniac", ConsoleOut);
        Assert.DoesNotContain("another chance", ConsoleOut);
    }

    [Fact]
    public void dying_while_already_dead_ends_the_game()
    {
        State.Score = 15;
        State.Deaths = 1;
        Flags.Dead = true;
        var hades = Get<EntranceToHades>();
        Location = hades;

        Die();

        Assert.Equal(15, State.Score);
        Assert.Equal(1, State.Deaths);
        Assert.True(Flags.Done);
        Assert.Same(hades, Location);
        Assert.Contains("talented person", ConsoleOut);
        Assert.DoesNotContain("You have died", ConsoleOut);
        Assert.DoesNotContain("another chance", ConsoleOut);
    }

    private void Die()
    {
        var dead = Routines.GetJigsUp();
        dead.DeathMessage = "You died.";
        Assert.True(dead.Handler(), ConsoleOut);
    }
}
