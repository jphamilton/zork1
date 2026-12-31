using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Things;
using Random = Zork1.Library.Utilities.Random;

namespace Tests.Scenarios;

public class TrollTests : BaseTestFixture
{
    public TrollTests()
    {
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Fact]
    public void he_blocks_the_east_and_west_while_the_south_stays_open()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();

        Assert.Same(troll, axe.Parent);
        Assert.True(axe.Scenery);
        Assert.True(axe.Weapon);
        Assert.False(Flags.Troll);
        Assert.Contains("brandishing a bloody axe", troll.Describe());

        Execute("look");

        Assert.Contains("Bloodstains", ConsoleOut);
        Assert.Contains("nasty-looking troll", ConsoleOut);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);

        ClearOutput();
        Execute("south");

        Assert.Same(Get<Cellar>(), Location);
    }

    [Fact]
    public void the_room_is_dark_without_a_lamp()
    {
        Flags.AlwaysLit = false;
        InTheTrollRoom();

        Execute("examine troll");

        Assert.Contains("It's too dark to see!", ConsoleOut);
    }

    [Theory]
    [InlineData("take troll")]
    [InlineData("move troll")]
    public void taking_or_moving_him_gets_you_spit_on(string command)
    {
        var troll = InTheTrollRoom();

        Execute(command);

        Assert.Contains("~Better luck next time~", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Fact]
    public void examining_him_shows_the_axe()
    {
        InTheTrollRoom();

        Execute("examine troll");

        Assert.Contains("brandishing a bloody axe", ConsoleOut);
        Assert.Contains("blocks all passages", ConsoleOut);
    }

    [Fact]
    public void he_will_not_talk()
    {
        InTheTrollRoom();

        Execute("tell troll");

        Assert.Contains("isn't much of a conversationalist", ConsoleOut);
    }

    [Fact]
    public void he_mutters_when_you_listen()
    {
        InTheTrollRoom();

        Execute("listen to troll");

        Assert.Contains("guttural tongue", ConsoleOut);
    }

    [Fact]
    public void he_returns_a_greeting_while_he_blocks_the_way()
    {
        InTheTrollRoom();

        Execute("hello troll");

        Assert.Contains("bows his head", ConsoleOut);
        Assert.False(Flags.Troll);
    }

    [Fact]
    public void he_cannot_hear_a_greeting_once_he_is_out_cold()
    {
        var troll = InTheTrollRoom();
        Flags.Troll = true;

        Execute("hello troll");

        Assert.Contains("can't hear you", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.True(Flags.Troll);
    }

    [Fact]
    public void a_poke_with_the_sword_is_laughed_off()
    {
        var troll = InTheTrollRoom();
        var sword = Inv<Sword>();

        Execute("poke troll with sword");

        Assert.Contains("laughs at your puny gesture", ConsoleOut);
        Assert.False(troll.Fight);
        Assert.Same(player, sword.Parent);
        Assert.False(Flags.Troll);
    }

    [Fact]
    public void poking_him_asks_what_you_will_use()
    {
        var troll = InTheTrollRoom();

        Execute("poke troll");

        Assert.Contains("What do you want to poke the troll with?", ConsoleOut);
        Assert.DoesNotContain("laughs", ConsoleOut);
        Assert.False(troll.Fight);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
    }

    [Fact]
    public void he_eats_the_lunch()
    {
        var troll = InTheTrollRoom();
        var lunch = Inv<Lunch>();
        Random.Script(0);

        Execute("give lunch to troll");

        Assert.Contains("gleefully eats it", ConsoleOut);
        Assert.Null(lunch.Parent);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.False(troll.Fight);
        Assert.False(Flags.Troll);
    }

    [Theory]
    [InlineData("give sword to troll", "graciously accepts")]
    [InlineData("throw sword at troll", "remarkably coordinated")]
    public void a_sword_he_does_not_swallow_is_thrown_back(string command, string line)
    {
        var troll = InTheTrollRoom();
        var sword = Inv<Sword>();
        Random.Script(20);

        Execute(command);

        Assert.Contains(line, ConsoleOut);
        Assert.Contains("throws it back", ConsoleOut);
        Assert.Contains("falls to the floor", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), sword.Parent);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Theory]
    [InlineData("give sword to troll")]
    [InlineData("throw sword at troll")]
    public void swallowing_a_weapon_kills_him_and_opens_the_passages(string command)
    {
        var troll = InTheTrollRoom();
        var sword = Inv<Sword>();
        var axe = Get<BloodyAxe>();
        Random.Script(0);

        Execute(command);

        Assert.Contains("internal hemorrhage", ConsoleOut);
        Assert.Contains("black fog", ConsoleOut);
        Assert.Null(sword.Parent);
        Assert.Null(troll.Parent);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.False(axe.Scenery);
        Assert.True(axe.Weapon);
        Assert.True(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Same(Get<EastWestPassage>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Same(Get<TrollRoom>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Same(Get<Maze1>(), Location);
    }

    [Fact]
    public void handing_his_axe_back_only_confuses_him()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        axe.Move(player);
        Random.Script(50);

        Execute("give axe to troll");

        Assert.Contains("scratches his head", ConsoleOut);
        Assert.Contains("takes the axe", ConsoleOut);
        Assert.Same(troll, axe.Parent);
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
    }

    [Theory]
    [InlineData("give axe to troll")]
    [InlineData("throw axe at troll")]
    public void you_cannot_give_him_the_axe_he_is_already_holding(string command)
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();

        Execute(command);

        Assert.Contains("You don't have the bloody axe.", ConsoleOut);
        Assert.Same(troll, axe.Parent);
        Assert.False(troll.Fight);
        Assert.False(Flags.Troll);
    }

    [Fact]
    public void the_axe_cannot_be_taken_off_him()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();

        Execute("take axe");

        Assert.Contains("swings it out of your reach", ConsoleOut);
        Assert.Same(troll, axe.Parent);
        Assert.Contains("brandishing a bloody axe", troll.Describe());
        Assert.False(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Fact]
    public void the_axe_is_white_hot_on_the_floor_until_he_is_beaten()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        axe.MoveHere();
        axe.Scenery = false;

        Execute("take axe");

        Assert.Contains("seems white-hot", ConsoleOut);
        Assert.Contains("can't hold on to it", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.Same(Get<TrollRoom>(), troll.Parent);

        Flags.Troll = true;
        Execute("take axe");

        Assert.Same(player, axe.Parent);
    }

    [Fact]
    public void a_miss_leaves_him_blocking_the_exits()
    {
        var troll = InTheTrollRoom();
        var sword = Inv<Sword>();
        var axe = Get<BloodyAxe>();
        Random.Script(0, 0);

        Execute("attack troll with sword");

        Assert.Contains("misses the troll by an inch", ConsoleOut);
        Assert.Same(troll, axe.Parent);
        Assert.Same(player, sword.Parent);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.Equal(1, troll.Strength);
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Fact]
    public void a_killing_blow_drops_the_axe_and_opens_the_passages()
    {
        var troll = InTheTrollRoom();
        var sword = Inv<Sword>();
        var axe = Get<BloodyAxe>();
        Random.Script(7, 0);

        Execute("attack troll with sword");

        Assert.Contains("removes his head", ConsoleOut);
        Assert.Contains("black fog", ConsoleOut);
        Assert.Null(troll.Parent);
        Assert.Same(player, sword.Parent);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.False(axe.Scenery);
        Assert.True(axe.Weapon);
        Assert.True(Flags.Troll);
        Assert.False(troll.Fight);

        ClearOutput();
        Execute("east");

        Assert.Same(Get<EastWestPassage>(), Location);
    }

    [Fact]
    public void a_knockout_blow_leaves_him_unconscious_and_opens_the_passages()
    {
        var troll = InTheTrollRoom();
        Inv<Sword>();
        var axe = Get<BloodyAxe>();
        Random.Script(5, 0);

        Execute("attack troll with sword");

        Assert.Contains("into dreamland", ConsoleOut);
        Assert.DoesNotContain("black fog", ConsoleOut);
        Assert.Contains("unconscious troll", troll.Describe());
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.True(troll.Strength < 0);
        Assert.False(troll.Fight);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.False(axe.Scenery);
        Assert.True(axe.Weapon);
        Assert.True(Flags.Troll);

        Execute("east");

        Assert.Same(Get<EastWestPassage>(), Location);
    }

    [Fact]
    public void he_wakes_up_and_takes_his_axe_back()
    {
        var troll = InTheTrollRoom();
        Inv<Sword>();
        Random.Script(5, 0);
        Execute("attack troll with sword");
        ClearOutput();

        // nobody wakes on the first turn, and then the chance is 25%
        Clock.Run(true);
        Assert.True(troll.Strength < 0);
        Random.Script(25);
        Clock.Run(true);

        Assert.Contains("The troll stirs", ConsoleOut);
        Assert.True(troll.Strength > 0);
        Assert.Same(troll, Get<BloodyAxe>().Parent);
        Assert.False(Flags.Troll);
    }

    [Theory]
    [InlineData(true, "The unarmed troll cannot defend himself")]
    [InlineData(false, "The unconscious troll cannot defend himself")]
    public void a_blow_while_he_is_unconscious_kills_him(bool axeOnTheFloor, string message)
    {
        var troll = InTheTrollRoom();
        Inv<Sword>();
        troll.Strength = -2;
        Flags.Troll = true;

        if (axeOnTheFloor)
        {
            Get<BloodyAxe>().MoveHere();
        }

        Execute("attack troll with sword");

        Assert.Contains(message, ConsoleOut);
        Assert.Null(troll.Parent);
        Assert.True(Flags.Troll);
    }

    [Fact]
    public void with_his_axe_back_he_can_defend_himself_again()
    {
        var troll = InTheTrollRoom();
        DisarmHim();
        Random.Script(0);
        Clock.Run(true);
        Assert.Same(troll, Get<BloodyAxe>().Parent);
        ClearOutput();
        Random.Script(0, 0);

        Execute("attack troll with sword");

        Assert.DoesNotContain("unarmed", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
    }

    [Fact]
    public void swinging_a_weapon_at_him_is_an_attack()
    {
        var troll = InTheTrollRoom();
        Inv<Sword>();
        Random.Script(7, 0);

        Execute("swing sword at troll");

        Assert.Contains("removes his head", ConsoleOut);
        Assert.Null(troll.Parent);
    }

    [Fact]
    public void a_disarming_blow_drops_the_axe_and_he_still_blocks_the_way()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();

        DisarmHim();

        Assert.Contains("knocked to the floor", ConsoleOut);
        Assert.Contains("leaving him unarmed", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.False(axe.Scenery);
        Assert.True(axe.Weapon);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.Contains("brandishing a bloody axe", troll.Describe());
        Assert.Equal(1, troll.Strength);
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Fact]
    public void he_picks_the_axe_up_again_and_says_so()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        DisarmHim();
        ClearOutput();
        Random.Script(0);

        Clock.Run(true);

        Assert.Contains("recovers his weapon", ConsoleOut);
        Assert.Same(troll, axe.Parent);
        Assert.True(axe.Scenery);
        Assert.False(axe.Weapon);
        Assert.Contains("brandishing a bloody axe", troll.Describe());
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);
    }

    [Fact]
    public void he_cowers_when_you_keep_the_axe()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        var sword = Inv<Sword>();
        Random.Script(50);

        axe.Move(player);
        Execute("give sword to troll");
        ClearOutput();

        Clock.Run(true);

        Assert.Contains("cowers in terror", ConsoleOut);
        Assert.Contains("pathetically babbling", troll.Describe());
        Assert.Same(player, axe.Parent);
        Assert.Same(Get<TrollRoom>(), sword.Parent);
        Assert.Same(Get<TrollRoom>(), troll.Parent);
        Assert.True(troll.Fight);
        Assert.False(Flags.Troll);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    [Fact]
    public void an_unarmed_troll_dies_on_the_next_blow()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        var sword = Inv<Sword>();
        DisarmHim();
        ClearOutput();

        Execute("attack troll with sword");

        Assert.Contains("unarmed troll cannot defend himself", ConsoleOut);
        Assert.Contains("black fog", ConsoleOut);
        Assert.Null(troll.Parent);
        Assert.Same(player, sword.Parent);
        Assert.Same(Get<TrollRoom>(), axe.Parent);
        Assert.True(Flags.Troll);

        ClearOutput();
        Execute("west");

        Assert.Same(Get<Maze1>(), Location);
    }

    [Fact]
    public void the_first_turn_beside_an_unconscious_troll_leaves_the_way_open()
    {
        var troll = InTheTrollRoom();
        troll.Strength = -2;
        Flags.Troll = true;

        Clock.Run(true);

        Assert.DoesNotContain("stirs", ConsoleOut);
        Assert.Equal(-2, troll.Strength);
        Assert.Equal(25, troll.Definition.WakeUpChance);
        Assert.True(Flags.Troll);

        Execute("east");

        Assert.Same(Get<EastWestPassage>(), Location);
    }

    [Fact]
    public void leaving_him_unconscious_shuts_the_passages()
    {
        var troll = InTheTrollRoom();
        var axe = Get<BloodyAxe>();
        troll.Strength = -2;
        Flags.Troll = true;

        Execute("south");

        Assert.Same(Get<Cellar>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.DoesNotContain("stirs", ConsoleOut);
        Assert.Equal(2, troll.Strength);
        Assert.False(troll.Fight);
        Assert.False(Flags.Troll);
        Assert.Same(troll, axe.Parent);
        Assert.Contains("brandishing a bloody axe", troll.Describe());
        Assert.Same(Get<TrollRoom>(), troll.Parent);

        ClearOutput();
        Execute("north");

        Assert.Same(Get<TrollRoom>(), Location);

        ClearOutput();
        Execute("east");

        Assert.Contains("menacing gesture", ConsoleOut);
        Assert.Same(Get<TrollRoom>(), Location);
    }

    private Troll InTheTrollRoom()
    {
        Location = Get<TrollRoom>();
        return Get<Troll>();
    }

    private void DisarmHim()
    {
        Inv<Sword>();
        Random.Script(3, 0, 0);
        Execute("attack troll with sword");
    }
}
