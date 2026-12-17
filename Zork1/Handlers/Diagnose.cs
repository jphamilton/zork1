using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;

namespace Zork1.Handlers;

public class Diagnose : Sub
{
    public override bool Handler(Object noun, Object second)
    {
        var fightStrength = Player.FightStrength(false);
        var wounds = Player.Strength;
        var remainingStrength = fightStrength + wounds;

        var healFunction = Get<HealFunction>();
        var healTime = Clock.Ticks(healFunction);

        if (healTime == 0)
        {
            wounds = 0;
        }
        else
        {
            wounds = 0 - wounds;
        }

        string diagnosis = wounds switch
        {
            0 => "You are in perfect health.",
            1 => "You have a light wound,",
            2 => "You have a serious wound,",
            3 => "You have several wounds,",
            _ => "You have serious wounds,"
        };

        if (wounds > 0)
        {
            var cureTime = (30 * (wounds - 1)) + healTime;
            diagnosis += $" which will be cured after {cureTime} moves.";
        }

        Print(diagnosis);

        if (remainingStrength <= 0)
        {
            Print("You are at death's door.");
        }
        else if (remainingStrength == 1)
        {
            Print("You can be killed by one more light wound.");
        }
        else if (remainingStrength == 2)
        {
            Print("You can be killed by a serious wound.");
        }
        else if (remainingStrength == 3)
        {
            Print("You can survive one serious wound.");
        }
        else
        {
            Print("You are strong enough to take several wounds.");
        }

        if (State.Deaths == 0)
        {
            return true;
        }

        var times = State.Deaths == 1 ? "once" : "twice";

        return Print($"You have been killed {times}.");
    }
}