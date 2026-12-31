using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Rooms;
using Zork1.Things;

namespace Tests.Scenarios;

public class MapTests : BaseTestFixture
{
    public MapTests()
    {
        Flags.AlwaysLit = true;
    }

    [Theory]
    [InlineData(typeof(Maze9), "northeast", typeof(Maze7))]
    [InlineData(typeof(WindingPassage), "north", typeof(MirrorRoom2))]
    [InlineData(typeof(MineEntrance), "in", typeof(SqueakyRoom))]
    [InlineData(typeof(MineEntrance), "west", typeof(SqueakyRoom))]
    public void exits_lead_where_the_original_does(Type from, string direction, Type to)
    {
        Location = Find(from);

        Execute(direction);

        Assert.Same(Find(to), Location);
    }

    [Theory]
    [InlineData(typeof(River1))]
    [InlineData(typeof(FrigidRiver))]
    [InlineData(typeof(River2))]
    [InlineData(typeof(River3))]
    [InlineData(typeof(River4))]
    public void you_cannot_go_upstream(Type river)
    {
        var boat = Get<MagicBoat>();
        boat.Move(Find(river));
        player.Move(boat);

        Execute("up");

        Assert.Contains("You cannot go upstream due to strong currents.", ConsoleOut);
        Assert.Same(Find(river), Location);
    }

    [Fact]
    public void walking_around_the_house_visits_every_side()
    {
        Location = Get<WestOfHouse>();
        CheckCircuit("walk around house", Get<NorthOfHouse>(), Get<BehindHouse>(), Get<SouthOfHouse>(), Get<WestOfHouse>());
    }

    [Fact]
    public void walking_around_inside_goes_between_the_kitchen_and_the_attic()
    {
        Location = Get<LivingRoom>();
        CheckCircuit("walk around house", Get<Kitchen>(), Get<Attic>(), Get<Kitchen>());
    }

    [Fact]
    public void walking_around_the_forest_visits_every_part()
    {
        Location = Get<Forest1>();
        CheckCircuit("walk around forest", Get<Forest2>(), Get<Forest4>(), Get<ForestPath>(), Get<Clearing2>(), Get<Forest1>());
    }

    [Theory]
    [InlineData("go around house")]
    [InlineData("walk to mailbox")]
    [InlineData("go over boards")]
    public void go_is_understood_with_a_preposition(string command)
    {
        Location = Get<WestOfHouse>();

        Execute(command);

        Assert.DoesNotContain("isn't one I recognize", ConsoleOut);
    }

    [Fact]
    public void jumping_from_the_tree_lands_you_on_the_path()
    {
        var tree = Get<UpATree>();
        Location = tree;

        Execute("jump");

        Assert.Contains("you manage to land on your feet", ConsoleOut);
        Assert.Same(Get<ForestPath>(), Location);
        Assert.Null(tree.Parent);
    }

    [Theory]
    [InlineData("southwest")]
    [InlineData("in")]
    public void the_secret_path_is_missing_until_you_win(string command)
    {
        Location = Get<WestOfHouse>();

        Execute(command);
        Assert.Contains("You can't go that way.", ConsoleOut);
        Assert.Same(Get<WestOfHouse>(), Location);

        Flags.Won = true;
        Execute(command);
        Assert.Same(Get<StoneBarrow>(), Location);
    }

    [Fact]
    public void the_one_you_offer_it_to_refuses()
    {
        Location = Get<BatRoom>();
        Inv<CloveOfGarlic>();
        Inv<Lunch>();

        Execute("give lunch to bat");

        Assert.Contains("The bat refuses it politely.", ConsoleOut);
    }

    private void CheckCircuit(string command, params Room[] rooms)
    {
        foreach (var room in rooms)
        {
            Execute(command);
            Assert.Same(room, Location);
        }
    }

    private static Room Find(Type type) => (Room)Objects.All.Single(x => x.GetType() == type);
}
