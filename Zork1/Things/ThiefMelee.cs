using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Rooms;

namespace Zork1.Things;

public partial class Thief : Villain
{
    public override bool OnDisarmed()
    {
        if (Has(stiletto) || !Parent.Has(stiletto))
        {
            return false;
        }

        stiletto.Move(this);
        stiletto.Scenery = true;

        if (!Location.Has(this))
        {
            return true;
        }

        return Print("The robber, somewhat surprised at this turn of events, nimbly retrieves his stiletto.");
    }

    public override bool OnKilled()
    {
        stiletto.MoveHere();
        stiletto.Scenery = false;

        var dropped = ThiefDies(Location);

        // The original leaves these invisible outside the Treasure Room, which loses them for good.
        foreach (var obj in dropped)
        {
            obj.Concealed = false;
        }

        if (Location is TreasureRoom)
        {
            var revealed = new List<Object>();

            foreach (var obj in Location.Children.ToList())
            {
                if (obj == this || obj is Chalice || obj == player)
                {
                    continue;
                }

                obj.Concealed = false;
                revealed.Add(obj);
            }

            Print("^The chalice is now safe to take.");

            if (revealed.Count > 0)
            {
                Print("^As the thief dies, the power of his magic decreases, and his treasures reappear:");
                Print(Describer.DisplayList(revealed));
            }
        }
        else if (dropped.Count > 0)
        {
            Print("^His booty remains.");
        }

        StopDaemon();

        return true;
    }

    public override bool OnAttacked()
    {
        if (!Location.Has<Thief>() || Concealed || 20 <= Random.Number(100))
        {
            return false;
        }

        Fight = true;

        return true;
    }

    public override bool OnKnockedOut()
    {
        var stiletto = MoveHere<Stiletto>();
        stiletto.Scenery = false;
        Fight = false;
        Description = ThiefOutDesc;
        StopDaemon();
        return true;
    }

    public override bool OnWakeUp()
    {
        if (Parent == Location)
        {
            Fight = true;
            Print("The robber revives, briefly feigning continued unconsciousness, and, when he sees his moment, scrambles away from you.");
        }

        StartDaemon();
        Description = ThiefDesc;

        return RetreiveStiletto();
    }
}
