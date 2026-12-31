using Zork1.Handlers;
using Zork1.Library.Things;
using Zork1.Things;

namespace Zork1.Library;

public static class MovePlayer
{
    public static bool To<T>(bool showRoomDesc = true) where T : Room
    {
        var room = Objects.Get<T>();
        To(room, showRoomDesc);
        return true;
    }

    public static bool To(Room room, bool showRoomDesc = true)
    {
        Move(room, showRoomDesc);
        return true;
    }

    private static void Move(Room room, bool showRoomDesc)
    {
        var previous = Player.Location;

        if (room.RMUNGBIT)
        {
            Output.Print(room.Description);
            return;
        }

        if (Player.InVehicle)
        {
            var boat = Player.Parent;
            var onWater = boat.Parent.WaterRoom;

            if (room.DryLand && !onWater)
            {
                // you're in a boat, but the boat is on shore
                Output.Print($"You can't go there in a {boat}.");
                return;
            }

            if (room.DryLand && !previous.DryLand && !Flags.Dead)
            {
                // landing on shore
                Output.Print($"The {boat} comes to a rest on the shore.");
            }

            // the player stays aboard
            boat.Move(room);
        }
        else
        {
            if (!room.DryLand)
            {
                // trying to move from land to water without boat
                Output.Print("You can't go there without a vehicle.");
                return;
            }

            Player.Location = room;
        }

        // leave the old room before entering the new one: both can control the same daemon
        previous?.GetAfterRoutine(typeof(Exit))?.Invoke();

        var wasLit = State.Lit;
        var isLit = Query.Light(room);

        State.Lit = isLit;

        if (wasLit && !isLit)
        {
            Output.Print("^You have moved into a dark place.");
        }

        // grue!!!
        if (!wasLit && !isLit && 80 > Random.Number(100))
        {
            if (Flags.GrueRepellent)
            {
                Output.Print("There are sinister gurgling noises in the darkness all around you!");
            }
            else
            {
                var location = Player.InVehicle ? Player.Parent.Name : "room";
                Player.JigsUp($"Oh, no! A lurking grue slithered into the {location} and devoured you!");
                return;
            }
        }

        if (showRoomDesc)
        {
            CurrentRoom.Look(false, isLit);
        }

        room.Initial?.Invoke();

        Score.ScoreObject(room);

        if (Player.Location != room)
        {
            // something in the room moved the player on
            return;
        }

        if (isLit)
        {
            room.Visited = !room.MazeRoom;
        }

        room.GetAfterRoutine(typeof(Enter))?.Invoke();
    }
}
