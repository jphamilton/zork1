using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Things;

namespace Zork1.Handlers;

public class Attack : Combat
{
    public override bool Handler(Object noun, Object second)
    {
        if (!noun.Animate)
        {
            return Print($"I've known strange people, but fighting {noun.IName}?");
        }

        if (second == null || second is PairOfHands)
        {
            return Print($"Trying to attack a {noun} with your bare hands is suicidal.");
        }

        if (!Player.Has(second))
        {
            return Print($"You aren't even holding {second.DName}.");
        }

        if (!second.Weapon)
        {
            return Print($"Trying to attack {noun.DName} with {second.IName} is suicidal.");
        }

        HeroBlow(noun, second);

        return true;
    }
}

//[ AttackSub o;
//  if( noun hasnt animate )
//    "I've known strange people, but fighting ", (a) noun, "?";
//  if( ~~second ) {
//    o = FindOneItemWithAttr(player, weapon);
//    if( o ) {
//      print "(with ", (the) o, ")^";
//      << Attack noun o >>;
//    }
//  } else
//    o = second;
//  if( ~~o || o == pair_of_hands )
//    "Trying to attack ", (a) noun, " with your bare hands is suicidal.";
//  if( o notin player )
//    "You aren't even holding ", (the) o, ".";
//  if( o hasnt weapon )
//    "Trying to attack ", (the) noun, " with ", (a) o, " is suicidal.";
//  if( o == rusty_knife ) 
//    return JigsUp("As the knife approaches its victim, your mind is submerged 
//                   by an overmastering will. Slowly, your hand turns, until 
//                   the rusty blade is an inch from your neck. The knife seems 
//                   to sing as it savagely slits your throat.");
//  if( RunLife(noun, ##Attack) )
//    rtrue;
//  HeroBlow();
//  rtrue;
//];

public abstract class Combat : Sub
{
    protected CombatOutcome HeroBlow(Object noun, Object second)
    {
        if (noun is Adventurer)
        {
            JigsUp("If you insist.... Poof, you're dead.");
            return CombatOutcome.Killed;
        }

        var villain = (Villain)noun;
        var playerWeapon = second;

        villain.Fight = true;

        // Inform: if (player has staggered) { ... give player ~staggered; rtrue; }
        if (player.Staggered)
        {
            player.Staggered = false;
            Print("You are still recovering from that last blow, so your attack is ineffective.");
            return CombatOutcome.Missed;
        }

        var playerStrength = Player.FightStrength(true);

        if (playerStrength < 1)
        {
            playerStrength = 1;
        }

        // Weapon penalty is already folded into this. Wounds apply to it, then it is stored.
        var defense = villain.FightStrength(playerWeapon);
        var villainWeapon = MeleeDefinitions.FindWeapon(villain);

        CombatOutcome result;

        if (villainWeapon == null || defense < 0)
        {
            Print($"The {(villainWeapon == null ? "unarmed" : "unconscious")} {villain.Name} cannot defend himself: He dies.");
            result = CombatOutcome.Killed;
        }
        else
        {
            result = MeleeDefinitions.GetDefensiveResult(defense, playerStrength);

            if (result == CombatOutcome.Stagger && villainWeapon != null && 25 > Random.Number(100))
            {
                result = CombatOutcome.LoseWeapon;
            }

            var heroMessage = MeleeDefinitions.HeroMelee.AttackTypes[(int)result - 1].Messages.Pick();

            MeleeRoutine.Remark(heroMessage, second, villain);
        }

        if (result != CombatOutcome.Missed)
        {
            if (result == CombatOutcome.Hesitate) { /* no code */ }
            else if (result == CombatOutcome.Knockout) { defense = -Math.Abs(defense); }
            else if (result == CombatOutcome.Killed || result == CombatOutcome.SittingDuck) { defense = 0; }
            else if (result == CombatOutcome.LightWound) { defense = Math.Max(0, defense - 1); }
            else if (result == CombatOutcome.SeriousWound) { defense = Math.Max(0, defense - 2); }
            else if (result == CombatOutcome.Stagger) { villain.Staggered = true; }
            else if (result == CombatOutcome.LoseWeapon && villainWeapon != null)
            {
                villainWeapon.Scenery = false;
                villainWeapon.Weapon = true;
                villainWeapon.Move(Player.Location);
                SetLast.Object(villainWeapon);
            }
        }

        return VillainResult(villain, defense, result);
    }

    public static CombatOutcome VillainResult(Villain villain, int currentStrength, CombatOutcome result)
    {
        // Inform: villain.strength = def;
        villain.Strength = currentStrength;

        // Inform: if (~~def) { ... remove villain; villain.fight(2); return res; }
        if (currentStrength == 0) // dead: below zero is only unconscious
        {
            Print($"^Almost as soon as the {villain.Name} breathes his last breath, a cloud of sinister black fog envelops him, and when the fog lifts, the carcass has disappeared.");
            villain.Fight = false;
            villain.Remove();
            villain.FightAction(CombatFlags.DEAD); // Call villain's special death routine
            return result;
        }

        // Inform: if (res == 2) { villain.fight(3); return res; }
        if (result == CombatOutcome.Knockout)
        {
            villain.FightAction(CombatFlags.OUTCOLD); // Call villain's unconscious routine
        }

        return result;
    }
}