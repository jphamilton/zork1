using Zork1.Melee;

namespace Tests.Melee;

public class BlowWindowTests
{
    [Fact]
    public void helpless_defender_slides_toward_kills()
    {
        var weak = MeleeDefinitions.BlowWindow(1, 1);
        var middling = MeleeDefinitions.BlowWindow(1, 2);
        var strong = MeleeDefinitions.BlowWindow(1, 3);

        Assert.Equal(9, weak.Count);
        Assert.Equal(CombatOutcome.Missed, weak[0]);
        Assert.Equal(CombatOutcome.Knockout, weak[6]);
        Assert.Equal(weak.Skip(1), middling.Take(8));
        Assert.Equal(middling.Skip(1), strong.Take(8));
        Assert.Contains(CombatOutcome.Killed, strong);
    }

    [Fact]
    public void strength_two_defender_uses_the_punishing_list_once_the_attacker_can_keep_up()
    {
        var cautious = MeleeDefinitions.BlowWindow(2, 1);
        var punishing = MeleeDefinitions.BlowWindow(2, 2);

        Assert.Equal(5, cautious.Count(outcome => outcome == CombatOutcome.Missed));
        Assert.DoesNotContain(CombatOutcome.Knockout, cautious);
        Assert.Contains(CombatOutcome.Knockout, punishing);
    }

    [Fact]
    public void a_weaker_attacker_does_not_roll_the_dominant_list()
    {
        var losing = MeleeDefinitions.BlowWindow(5, 3);
        var even = MeleeDefinitions.BlowWindow(5, 5);
        var winning = MeleeDefinitions.BlowWindow(5, 7);

        Assert.Equal(5, losing.Count(outcome => outcome == CombatOutcome.Missed));
        Assert.DoesNotContain(CombatOutcome.SeriousWound, losing);
        Assert.Contains(CombatOutcome.SeriousWound, even);
        Assert.Equal(CombatOutcome.Missed, winning[0]);
        Assert.Equal(4, winning.Count(outcome => outcome == CombatOutcome.LightWound));
        Assert.NotEqual(losing, winning);
    }
}
