using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class RugTests : BaseTestFixture
{
    public RugTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Location = Get<LivingRoom>();
    }

    [Fact]
    public void the_living_room_hides_the_trap_door_under_the_rug()
    {
        var door = Get<TrapDoor>();

        Execute("look");

        Assert.Contains("a large oriental rug in the center of the room.", ConsoleOut);
        Assert.DoesNotContain("trap door", ConsoleOut);
        Assert.False(Flags.RugMoved);
        Assert.True(door.Concealed);
        Assert.False(door.Open);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("climb down stairs")]
    public void down_is_not_a_way_until_the_rug_is_moved(string command)
    {
        Execute(command);

        Assert.Contains("You can't go that way.", ConsoleOut);
        Assert.DoesNotContain("trap door", ConsoleOut);
        Assert.Same(Get<LivingRoom>(), Location);
        Assert.False(Flags.RugMoved);
    }

    [Theory]
    [InlineData("lift rug")]
    [InlineData("raise carpet")]
    public void lifting_the_rug_finds_an_irregularity(string command)
    {
        var door = Get<TrapDoor>();

        Execute(command);

        Assert.Contains("too heavy to lift, but in trying to take it you have noticed an irregularity beneath it.", ConsoleOut);
        Assert.False(Flags.RugMoved);
        Assert.True(door.Concealed);

        ClearOutput();
        Execute("open trap");

        Assert.Contains("can't see any trap", ConsoleOut);
        Assert.True(door.Concealed);
    }

    [Fact]
    public void the_rug_is_too_heavy_to_carry()
    {
        var rug = Get<Carpet>();

        Execute("take rug");

        Assert.Contains("The rug is extremely heavy and cannot be carried.", ConsoleOut);
        Assert.NotSame(player, rug.Parent);
        Assert.False(Flags.RugMoved);
        Assert.True(Get<TrapDoor>().Concealed);
    }

    [Theory]
    [InlineData("move rug")]
    [InlineData("push rug")]
    [InlineData("pull carpet")]
    public void moving_the_rug_reveals_a_closed_trap_door(string command)
    {
        var door = Get<TrapDoor>();

        Execute(command);

        Assert.Contains("revealing the dusty cover of a closed trap door.", ConsoleOut);
        Assert.True(Flags.RugMoved);
        Assert.False(door.Concealed);
        Assert.False(door.Open);
        Assert.Same(door, Zork1.Library.Last.Noun);

        ClearOutput();
        Execute("look");

        Assert.Contains("a closed trap door at your feet.", ConsoleOut);
        Assert.DoesNotContain("oriental rug", ConsoleOut);

        ClearOutput();
        Execute("open it");

        Assert.Contains("rickety staircase descending into darkness.", ConsoleOut);
        Assert.True(door.Open);
    }

    [Fact]
    public void the_rug_cannot_be_moved_again()
    {
        Execute("move rug");
        ClearOutput();

        Execute("push rug");

        Assert.Contains("Having moved the carpet previously, you find it impossible to move it again.", ConsoleOut);
        Assert.True(Flags.RugMoved);
        Assert.False(Get<TrapDoor>().Open);
    }

    [Fact]
    public void lifting_the_moved_rug_is_only_too_heavy()
    {
        Execute("move rug");
        ClearOutput();

        Execute("lift rug");

        Assert.Contains("The rug is too heavy to lift.", ConsoleOut);
        Assert.DoesNotContain("irregularity", ConsoleOut);
        Assert.True(Flags.RugMoved);
    }

    [Fact]
    public void looking_under_the_rug_shows_the_door_and_drops_it()
    {
        var door = Get<TrapDoor>();

        Execute("look under rug");

        Assert.Contains("Underneath the rug is a closed trap door.", ConsoleOut);
        Assert.Contains("once again concealed from view.", ConsoleOut);
        Assert.False(Flags.RugMoved);
        Assert.True(door.Concealed);
        Assert.False(door.Open);

        ClearOutput();
        Execute("open trap");

        Assert.Contains("can't see any trap", ConsoleOut);
        Assert.True(door.Concealed);
    }

    [Fact]
    public void looking_under_the_moved_rug_is_dust()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        ClearOutput();

        Execute("look under rug");

        Assert.Contains("There is nothing but dust there.", ConsoleOut);
        Assert.False(door.Concealed);
        Assert.True(Flags.RugMoved);
    }

    [Theory]
    [InlineData("sit on rug")]
    [InlineData("climb on carpet")]
    public void sitting_on_the_rug_finds_an_irregularity(string command)
    {
        Execute(command);

        Assert.Contains("As you sit, you notice an irregularity underneath it.", ConsoleOut);
        Assert.Contains("you stand up again.", ConsoleOut);
        Assert.False(Flags.RugMoved);
        Assert.True(Get<TrapDoor>().Concealed);
        Assert.Same(Get<LivingRoom>(), Location);
    }

    [Fact]
    public void the_moved_rug_is_not_a_magic_carpet()
    {
        Execute("move rug");
        ClearOutput();

        Execute("sit on rug");

        Assert.Contains("I suppose you think it's a magic carpet?", ConsoleOut);
        Assert.True(Flags.RugMoved);
        Assert.Same(Get<LivingRoom>(), Location);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("climb down")]
    [InlineData("climb down stairs")]
    public void the_closed_trap_door_blocks_the_stairs(string command)
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        ClearOutput();

        Execute(command);

        Assert.Contains("The trap door is closed.", ConsoleOut);
        Assert.Same(Get<LivingRoom>(), Location);
        Assert.False(door.Open);
        Assert.Same(door, Zork1.Library.Last.Noun);

        ClearOutput();
        Execute("open it");

        Assert.True(door.Open);
        Assert.Contains("rickety staircase", ConsoleOut);
    }

    [Theory]
    [InlineData("open trap")]
    [InlineData("raise trap")]
    [InlineData("lift trap")]
    public void opening_the_trap_door_shows_the_staircase(string command)
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        ClearOutput();

        Execute(command);

        Assert.Contains("The door reluctantly opens to reveal a rickety staircase descending into darkness.", ConsoleOut);
        Assert.True(door.Open);
        Assert.False(door.Visited);

        ClearOutput();
        Execute("look");

        Assert.Contains("a rug lying beside an open trap door.", ConsoleOut);
    }

    [Fact]
    public void the_open_trap_door_can_be_closed_from_above()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        ClearOutput();

        Execute("close trap");

        Assert.Contains("The door swings shut and closes.", ConsoleOut);
        Assert.False(door.Open);
        Assert.False(door.Visited);

        ClearOutput();
        Execute("look");

        Assert.Contains("a closed trap door at your feet.", ConsoleOut);
    }

    [Fact]
    public void opening_the_open_trap_door_again_does_nothing()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        ClearOutput();
        Zork1.Library.Utilities.Random.Script(0);

        Execute("open trap");

        Assert.Contains("Look around.", ConsoleOut);
        Assert.DoesNotContain("rickety staircase", ConsoleOut);
        Assert.True(door.Open);
    }

    [Fact]
    public void the_closed_trap_door_will_not_be_entered()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        ClearOutput();

        Execute("enter trap");

        Assert.Contains("The trap door is closed.", ConsoleOut);
        Assert.Same(Get<LivingRoom>(), Location);
        Assert.False(door.Open);
        Assert.False(door.Visited);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("climb down stairs")]
    [InlineData("enter trap")]
    public void the_first_descent_bars_the_trap_door(string command)
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        CarryLamp();
        ClearOutput();

        Execute(command);

        Assert.Equal(1, Count("crashes shut"));
        Assert.Contains("The trap door crashes shut, and you hear someone barring it.", ConsoleOut);
        Assert.Contains("dark and damp cellar", ConsoleOut);
        Assert.Same(Get<Cellar>(), Location);
        Assert.False(door.Open);
        Assert.True(door.Visited);
        Assert.True(Get<Cellar>().Visited);
        Assert.Equal(0, Get<Cellar>().TakeValue);
        Assert.Equal(25, State.Score);
    }

    [Fact]
    public void going_down_in_the_dark_still_bars_the_door()
    {
        var door = Get<TrapDoor>();
        var cellar = Get<Cellar>();
        Execute("move rug");
        Execute("open trap");
        ClearOutput();

        Execute("down");

        Assert.Contains("The trap door crashes shut, and you hear someone barring it.", ConsoleOut);
        Assert.Contains("pitch black", ConsoleOut);
        Assert.Same(cellar, Location);
        Assert.False(door.Open);
        Assert.True(door.Visited);
        Assert.False(cellar.Visited);
        // the original scores a room when you enter it, lit or not
        Assert.Equal(0, cellar.TakeValue);
        Assert.Equal(25, State.Score);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("enter chute")]
    public void arriving_by_the_slide_bars_an_open_trap_door(string command)
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        CarryLamp();
        Location = Get<SlideRoom>();
        ClearOutput();

        Execute(command);

        Assert.Equal(1, Count("crashes shut"));
        Assert.Same(Get<Cellar>(), Location);
        Assert.False(door.Open);
        Assert.True(door.Visited);
        Assert.Equal(25, State.Score);
    }

    [Fact]
    public void a_later_descent_leaves_the_trap_door_open()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        CarryLamp();
        Execute("down");
        Location = Get<LivingRoom>();
        Execute("open trap");
        ClearOutput();

        Execute("down");

        Assert.DoesNotContain("crashes shut", ConsoleOut);
        Assert.Contains("Cellar", ConsoleOut);
        Assert.DoesNotContain("damp cellar", ConsoleOut);
        Assert.Same(Get<Cellar>(), Location);
        Assert.True(door.Open);
        Assert.True(door.Visited);
        Assert.Equal(25, State.Score);
    }

    [Theory]
    [InlineData("open trap")]
    [InlineData("unlock trap with key")]
    public void the_cellar_door_is_locked_from_above(string command)
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        CarryLamp();
        Inv<SkeletonKey>();
        Execute("down");
        ClearOutput();

        Execute(command);

        Assert.Contains("The door is locked from above.", ConsoleOut);
        Assert.False(door.Open);
        Assert.True(door.Visited);
        Assert.Same(Get<Cellar>(), Location);
    }

    [Fact]
    public void an_unbarred_trap_door_still_will_not_open_from_below()
    {
        var door = Get<TrapDoor>();
        door.Concealed = false;
        door.Open = false;
        door.Visited = false;
        Flags.RugMoved = true;
        CarryLamp();
        Location = Get<Cellar>();

        Execute("open trap");

        Assert.Contains("The door is locked from above.", ConsoleOut);
        Assert.False(door.Open);
        Assert.False(door.Visited);
        Assert.Same(Get<Cellar>(), Location);
    }

    [Fact]
    public void up_from_the_cellar_needs_the_trap_door_open()
    {
        var door = Get<TrapDoor>();
        door.Concealed = false;
        door.Open = false;
        Flags.RugMoved = true;
        CarryLamp();
        Location = Get<Cellar>();

        Execute("up");

        Assert.Contains("The trap door is closed.", ConsoleOut);
        Assert.Same(Get<Cellar>(), Location);
        Assert.False(door.Open);
        Assert.Same(door, Zork1.Library.Last.Noun);

        ClearOutput();
        door.Open = true;
        Execute("up");

        Assert.Same(Get<LivingRoom>(), Location);
        Assert.True(door.Open);
        Assert.Contains("a rug lying beside an open trap door.", ConsoleOut);
    }

    [Fact]
    public void entering_the_open_trap_door_from_the_cellar_goes_up()
    {
        var door = Get<TrapDoor>();
        door.Concealed = false;
        door.Open = true;
        door.Visited = true;
        Flags.RugMoved = true;
        CarryLamp();
        Location = Get<Cellar>();

        Execute("enter trap");

        Assert.Same(Get<LivingRoom>(), Location);
        Assert.True(door.Open);
        Assert.True(door.Visited);
        Assert.DoesNotContain("crashes shut", ConsoleOut);
    }

    [Fact]
    public void closing_an_open_trap_door_from_the_cellar_locks_it()
    {
        var door = Get<TrapDoor>();
        door.Concealed = false;
        door.Open = true;
        door.Visited = true;
        Flags.RugMoved = true;
        CarryLamp();
        Location = Get<Cellar>();

        Execute("close trap");

        Assert.Contains("The door closes and locks.", ConsoleOut);
        Assert.False(door.Open);
        Assert.False(door.Visited);
        Assert.Same(Get<Cellar>(), Location);

        ClearOutput();
        Execute("up");

        Assert.Contains("The trap door is closed.", ConsoleOut);
        Assert.Same(Get<Cellar>(), Location);
    }

    [Fact]
    public void closing_the_shut_trap_door_from_the_cellar_is_already_closed()
    {
        var door = Get<TrapDoor>();
        door.Concealed = false;
        door.Open = false;
        door.Visited = true;
        Flags.RugMoved = true;
        CarryLamp();
        Location = Get<Cellar>();

        Execute("close trap");

        Assert.Contains("The door is already closed.", ConsoleOut);
        Assert.DoesNotContain("closes and locks", ConsoleOut);
        Assert.False(door.Open);
        Assert.True(door.Visited);
    }

    [Fact]
    public void looking_under_the_closed_trap_door_stays_shut()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        ClearOutput();

        Execute("look under trap");

        Assert.Contains("It's closed.", ConsoleOut);
        Assert.False(door.Open);
    }

    [Fact]
    public void looking_under_the_open_trap_door_shows_the_stairs()
    {
        var door = Get<TrapDoor>();
        Execute("move rug");
        Execute("open trap");
        ClearOutput();

        Execute("look under trap");

        Assert.Contains("You see a rickety staircase descending into darkness.", ConsoleOut);
        Assert.True(door.Open);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("climb chimney")]
    [InlineData("go up chimney")]
    public void the_chimney_is_a_bad_idea_empty_handed(string command)
    {
        var studio = Get<Studio>();
        studio.Light = true;
        Location = studio;

        Execute(command);

        Assert.Contains("Going up empty-handed is a bad idea.", ConsoleOut);
        Assert.Same(Get<Studio>(), Location);
    }

    [Fact]
    public void the_dark_studio_hides_the_chimney()
    {
        Location = Get<Studio>();

        Execute("climb chimney");

        Assert.Contains("It's too dark to see!", ConsoleOut);
        Assert.Same(Get<Studio>(), Location);
    }

    [Fact]
    public void the_chimney_requires_the_lamp()
    {
        var door = Get<TrapDoor>();
        door.Visited = true;
        Inv<Sword>();
        Location = Get<Studio>();

        Execute("up");

        Assert.Contains("You can't get up there with what you're carrying.", ConsoleOut);
        Assert.Same(Get<Studio>(), Location);
        Assert.True(door.Visited);
        Assert.Same(player, Get<Sword>().Parent);
    }

    [Fact]
    public void the_lamp_and_one_other_thing_fit_up_the_chimney()
    {
        var door = Get<TrapDoor>();
        door.Open = false;
        door.Visited = true;
        Inv<BrassLantern>();
        Inv<Sword>();
        Location = Get<Studio>();

        Execute("up");

        Assert.Same(Get<Kitchen>(), Location);
        Assert.False(door.Visited);
        Assert.False(door.Open);
        Assert.Same(player, Get<BrassLantern>().Parent);
        Assert.Same(player, Get<Sword>().Parent);
    }

    [Fact]
    public void three_things_will_not_fit_up_the_chimney()
    {
        var door = Get<TrapDoor>();
        door.Visited = true;
        Inv<BrassLantern>();
        Inv<Sword>();
        Inv<Advertisement>();
        Location = Get<Studio>();

        Execute("up");

        Assert.Contains("You can't get up there with what you're carrying.", ConsoleOut);
        Assert.Same(Get<Studio>(), Location);
        Assert.True(door.Visited);
        Assert.Same(player, Get<BrassLantern>().Parent);
    }

    [Fact]
    public void a_full_bottle_counts_as_one_thing_in_the_chimney()
    {
        var door = Get<TrapDoor>();
        var bottle = Inv<GlassBottle>();
        var water = Get<QuantityOfWater>();
        door.Open = false;
        door.Visited = true;
        Inv<BrassLantern>();
        Location = Get<Studio>();

        Assert.Same(bottle, water.Parent);
        Assert.Equal(2, player.Children.Count);

        Execute("up");

        Assert.Same(Get<Kitchen>(), Location);
        Assert.False(door.Visited);
        Assert.Same(player, bottle.Parent);
        Assert.Same(bottle, water.Parent);
    }

    [Fact]
    public void climbing_the_chimney_leaves_an_open_trap_door_barred()
    {
        var door = Get<TrapDoor>();
        door.Open = true;
        door.Visited = true;
        Inv<BrassLantern>();
        Location = Get<Studio>();

        Execute("up");

        Assert.Same(Get<Kitchen>(), Location);
        Assert.True(door.Open);
        Assert.True(door.Visited);
    }

    [Theory]
    [InlineData("down")]
    [InlineData("climb down chimney")]
    [InlineData("go down chimney")]
    public void only_santa_climbs_down_the_kitchen_chimney(string command)
    {
        Location = Get<Kitchen>();

        Execute(command);

        Assert.Contains("Only Santa Claus climbs down chimneys.", ConsoleOut);
        Assert.Same(Get<Kitchen>(), Location);
    }

    [Fact]
    public void the_studio_chimney_leads_up()
    {
        var studio = Get<Studio>();
        studio.Light = true;
        Location = studio;

        Execute("examine chimney");

        Assert.Contains("The chimney leads upward, and looks climbable.", ConsoleOut);
    }

    [Fact]
    public void the_kitchen_chimney_leads_down()
    {
        Location = Get<Kitchen>();

        Execute("examine chimney");

        Assert.Contains("The chimney leads downward, and looks climbable.", ConsoleOut);
    }

    [Fact]
    public void climbing_the_kitchen_chimney_goes_up_to_the_attic()
    {
        Location = Get<Kitchen>();

        Execute("climb chimney");

        Assert.Same(Get<Attic>(), Location);
        Assert.DoesNotContain("Santa Claus", ConsoleOut);
    }

    private void CarryLamp()
    {
        var lamp = Inv<BrassLantern>();
        lamp.On = true;
        lamp.Light = true;
    }

    private int Count(string fragment)
    {
        return ConsoleOut.Split(fragment).Length - 1;
    }
}
