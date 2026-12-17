using Zork1.Library;
using Zork1.Library.Parsing;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Melee;

public class CombatTests : BaseTestFixture
{
    public CombatTests()
    {
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
    }

    [Fact]
    public void a_knockout_makes_the_next_blow_fatal()
    {
        Location = Get<TrollRoom>();
        player.Strength = -1;

        var troll = Get<Troll>();
        troll.Strength = 1;
        troll.Fight = true;

        // Helpless window: index 6 is a knockout, index 0 is a miss.
        // The miss is thrown while the player is out, so it becomes a sitting duck.
        Random.Script(6, 0, 1, 0, 0);

        var ex = Assert.Throws<DeathException>(() => Clock.Run(true));

        Assert.Contains("dead", ex.Message);
    }

    [Fact]
    public void leaving_wakes_the_troll_and_closes_the_passages()
    {
        var troll = Get<Troll>();
        troll.Strength = -2;
        troll.Fight = true;
        Flags.Troll = true;

        Location = Get<Cellar>();

        Clock.Run(true);

        Assert.Equal(2, troll.Strength);
        Assert.False(troll.Fight);
        Assert.False(Flags.Troll);
    }

    [Fact]
    public void the_sword_penalty_is_stored_with_the_wound_and_still_applies_on_the_counterattack()
    {
        Location = Get<TrollRoom>();
        Location.Light = true;
        State.Lit = true;

        var sword = Inv<Sword>();
        var troll = Get<Troll>();
        troll.Strength = 5;

        // Light wound on the cautious list, then a miss that is only a miss if the sword
        // still lowers the troll's attack strength.
        Random.Script(7, 0, 2, 0);

        var frame = Parser.Parse("attack troll with sword");
        Assert.False(frame.IsError, frame.Error);

        new Zork1.Library.Command(frame).Run();

        Assert.Same(sword, Context.Second);

        Clock.Run(true);

        Assert.Equal(3, troll.Strength);
        Assert.False(player.Staggered);
        Assert.Same(player, sword.Parent);
    }

    [Fact]
    public void a_stagger_can_knock_the_sword_out_of_your_hand()
    {
        Location = Get<TrollRoom>();
        var sword = Inv<Sword>();
        var troll = Get<Troll>();
        troll.Strength = 2;
        troll.Fight = true;

        // Punishing list index 3 is a stagger. Probability(25) then succeeds.
        Random.Script(3, 0, 0);

        Clock.Run(true);

        Assert.Same(Location, sword.Parent);
        Assert.False(player.Staggered);
    }
}
