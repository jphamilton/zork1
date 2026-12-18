using Zork1.Library.Things;

namespace Zork1.Library.Extensions;

public static class RoomListExtensions
{
    public static Room GetNext(this List<Room> rooms, bool wrap = true)
    {
        var index = rooms.Count > 0 ? rooms.IndexOf(Player.Location) : -1;

        if (index < 0)
        {
            return null;
        }

        index++;

        // Forest and the white house pass wrap=true, and their lists are built for this end test.
        if (wrap)
        {
            if (index >= rooms.Count - 1)
            {
                index = 0;
            }
        }
        else if (index >= rooms.Count)
        {
            return null;
        }

        return rooms[index];
    }

    public static bool GoNext(this List<Room> rooms, bool wrap = true)
    {
        var room = GetNext(rooms, wrap);

        if (room == null)
        {
            return false;
        }

        MovePlayer.To(room);
        return true;
    }

}
