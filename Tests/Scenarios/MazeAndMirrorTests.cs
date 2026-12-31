using Zork1.Library;
using Zork1.Library.Things;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class MazeAndMirrorTests : BaseTestFixture
{
    public MazeAndMirrorTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Theory]
    [InlineData("move leaves")]
    [InlineData("take leaves")]
    public void disturbing_the_leaves_reveals_the_grating(string command)
    {
        Location = Get<Clearing1>();
        Assert.True(Get<Grating>().Concealed);

        Execute(command);

        Assert.Contains("a grating is revealed", ConsoleOut);
        Assert.False(Get<Grating>().Concealed);
        Assert.True(Get<PileOfLeaves>().Moved);
    }

    [Fact]
    public void looking_under_the_leaves_does_not_move_them()
    {
        Location = Get<Clearing1>();

        Execute("look under leaves");

        Assert.Contains("Underneath the pile of leaves is a grating", ConsoleOut);
        Assert.True(Get<Grating>().Concealed);
    }

    [Fact]
    public void burning_the_leaves_burns_you()
    {
        Location = Get<Clearing1>();
        Inv<Torch>();

        Execute("burn leaves with torch");

        Assert.Contains("The leaves burn, and so do you.", ConsoleOut);
        Assert.Equal(1, State.Deaths);
        Assert.Null(Get<PileOfLeaves>().Parent);
    }

    [Fact]
    public void the_key_opens_the_grating_from_below()
    {
        Location = Get<GratingRoom>();
        Get<Grating>().Concealed = false;
        Inv<SkeletonKey>();

        Execute("unlock grating with key");
        Assert.Contains("The grate is unlocked.", ConsoleOut);

        ClearOutput();
        Execute("open grating");
        Assert.Contains("A pile of leaves falls onto your head", ConsoleOut);
        Assert.Same(Location, Get<PileOfLeaves>().Parent);
        Assert.True(Location.Light);

        Execute("up");
        Assert.Same(Get<Clearing1>(), Location);
    }

    [Fact]
    public void desecrating_the_skeleton_banishes_your_valuables()
    {
        Location = Get<Maze5>();
        var egg = Inv<JeweledEgg>();
        var sword = Inv<Sword>();

        // "skeleton" on its own could also be the key
        Execute("take bones");

        Assert.Contains("A ghost appears in the room", ConsoleOut);
        Assert.Same(Get<LandOfTheDead>(), egg.Parent);
        Assert.Same(player, sword.Parent);
    }

    [Fact]
    public void touching_the_mirror_swaps_the_rooms()
    {
        Location = Get<MirrorRoom1>();
        var lunch = Here<Lunch>();
        var sword = Get<Sword>();
        sword.Move(Get<MirrorRoom2>());
        var carried = Inv<BrassLantern>();

        Execute("touch mirror");

        Assert.Contains("There is a rumble from deep within the earth", ConsoleOut);
        Assert.Same(Get<MirrorRoom2>(), Location);
        Assert.Same(Get<MirrorRoom2>(), lunch.Parent);
        Assert.Same(Get<MirrorRoom1>(), sword.Parent);
        Assert.Same(player, carried.Parent);

        Execute("touch mirror");
        Assert.Same(Get<MirrorRoom1>(), Location);
    }

    [Fact]
    public void touching_it_with_something_only_tingles()
    {
        Location = Get<MirrorRoom1>();
        Inv<Sword>();

        Execute("touch mirror with sword");

        Assert.Contains("faint tingling transmitted through the sword", ConsoleOut);
        Assert.Same(Get<MirrorRoom1>(), Location);
    }

    [Fact]
    public void a_broken_mirror_is_unlucky_and_stops_working()
    {
        Location = Get<MirrorRoom1>();
        Inv<Sword>();

        Execute("attack mirror with sword");
        Assert.Contains("seven years' supply", ConsoleOut);
        Assert.True(Flags.MirrorBroken);
        Assert.False(Flags.Lucky);

        ClearOutput();
        Execute("attack mirror with sword");
        Assert.Contains("Haven't you done enough damage already?", ConsoleOut);

        Execute("touch mirror");
        Assert.Same(Get<MirrorRoom1>(), Location);
    }

    [Fact]
    public void echo_quiets_the_loud_room()
    {
        Location = Get<LoudRoom>();
        var bar = Get<PlatinumBar>();
        Assert.Contains("deafeningly loud", Location.Describe());

        Execute("echo");

        Assert.Contains("acoustics of the room change", ConsoleOut);
        Assert.Contains("eerie in its quietness", Location.Describe());

        Execute("take bar");
        Assert.Same(player, bar.Parent);
    }

    [Fact]
    public void the_loud_room_repeats_your_last_word()
    {
        Location = Get<LoudRoom>();
        Zork1.Library.Prompt.FakeInput("take bar");
        Zork1.Library.Prompt.FakeInput("west");

        Execute("look");

        Assert.Contains("bar bar...", ConsoleOut);
        Assert.Same(Get<RoundRoom>(), Location);
    }

    [Fact]
    public void the_loud_room_throws_you_out_every_time_while_the_water_falls()
    {
        Flags.DamOpen = true;

        for (var visit = 0; visit < 2; visit++)
        {
            Location = Get<RoundRoom>();
            ClearOutput();
            Execute("east");

            Assert.Contains("unbearably loud", ConsoleOut);
            Assert.False(Location is LoudRoom);
        }
    }
}
