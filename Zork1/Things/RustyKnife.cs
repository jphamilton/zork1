using Zork1.Handlers;
using Zork1.Library.Things;

namespace Zork1.Things;

public class RustyKnife : Object
{
    public RustyKnife()
    {
        TryTake = true;
        Takeable = true;
        Tool = true;
        Weapon = true;
        Size = 20;
    }

    public override void Initialize()
    {
        Name = "rusty knife";
        Adjectives = ["knife", "knives", "rusty"];
        Initial = "Beside the skeleton is a rusty knife.";

        Before<Take>(() =>
        {
            if (Player.Has<Sword>())
            {
                Print("As you pick up the rusty knife, your sword gives a single pulse of blinding blue light.");
            }

            return false;
        });

        Before<Attack>(() =>
        {
            if (Second != this || !Player.Has(this))
            {
                return false;
            }

            Remove();

            return JigsUp("As the knife approaches its victim, your mind is submerged by an overmastering will. Slowly, your hand " +
                "turns, until the rusty blade is an inch from your neck. The knife seems to sing as it savagely slits your throat.");
        });
    }
}
