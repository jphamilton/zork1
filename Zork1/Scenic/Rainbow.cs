using Zork1.Handlers;
using Zork1.Rooms;
using Zork1.Things;

namespace Zork1.Scenic;

public class Rainbow : Object
{
    public Rainbow()
    {
        Climable = true;
        Scenery = true;
    }

    public override void Initialize()
    {
        Name = "rainbow";
        Adjectives = ["rainbow"];

        Before<Climb>(() =>
        {
            // Before<Climb> also covers ClimbUp and ClimbDown.
            if (Verb is ClimbDown)
            {
                return false;
            }

            if (Flags.Rainbow && (Location.Is<AragainFalls>() || Location.Is<EndOfRainbow>()))
            {
                return GoTo<OnTheRainbow>();
            }

            if (!Location.CanGo<Up>())
            {
                return Print($"The {Name} doesn't lead upward.");
            }

            var next = Location.RoomTo<Up>();

            if (next == null || next == Location)
            {
                return true;
            }

            return GoTo(next);
        });

        Before<Enter, Cross>(() =>
        {
            if (Location.Is<CanyonView>())
            {
                return Print("From here?!?");
            }

            if (Flags.Rainbow)
            {
                if (Location.Is<AragainFalls>())
                {
                    return GoTo<EndOfRainbow>();
                }

                if (Location.Is<EndOfRainbow>())
                {
                    return GoTo<AragainFalls>();
                }

                return Print("You'll have to say which way...");
            }

            return Print("Can you walk on water vapor?");
        });

        Before<LookUnder>(() => Print("The Frigid River flows under the rainbow."));
    }
}