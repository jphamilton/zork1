using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Things;

namespace Tests.Scenarios;

public class CyclopsTests : BaseTestFixture
{
    private static readonly string[] Wrath =
    [
        "somewhat agitated",
        "getting more agitated",
        "looking for something",
        "salt and pepper",
        "unfriendly manner",
        "Become dinner",
    ];

    public CyclopsTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Fact]
    public void he_blocks_the_stairs_the_east_wall_and_the_living_room_door()
    {
        var cyclops = InTheCyclopsRoom();

        Assert.Same(Get<CyclopsRoom>(), cyclops.Parent);
        Assert.Contains("prepared to eat horses", cyclops.Describe());
        Assert.DoesNotContain("cyclops-sized opening", Get<CyclopsRoom>().Describe());

        Execute("up");

        Assert.Contains("doesn't look like he'll let you past", ConsoleOut);
        Assert.Same(Get<CyclopsRoom>(), Location);

        ClearOutput();
        Execute("east");

        Assert.Contains("east wall is solid rock", ConsoleOut);
        Assert.Same(Get<CyclopsRoom>(), Location);

        Location = Get<LivingRoom>();
        ClearOutput();
        Execute("west");

        Assert.Contains("nailed shut", ConsoleOut);
        Assert.Same(Get<LivingRoom>(), Location);
        Assert.Contains("nailed shut", Get<LivingRoom>().Describe());
    }

    [Theory]
    [InlineData("ulysses")]
    [InlineData("odysseus")]
    public void saying_his_fathers_nemesis_makes_him_flee(string name)
    {
        var cyclops = InTheCyclopsRoom();
        cyclops.Cyclowrath = 3;
        cyclops.Fight = true;
        cyclops.StartDaemon();

        Execute(name);

        Assert.Contains("knocking down the wall on the east", ConsoleOut);
        Assert.True(cyclops.Fled);
        Assert.True(cyclops.Asleep);
        Assert.False(cyclops.Fight);
        Assert.Null(cyclops.Parent);
        Assert.Contains("cyclops-sized opening", Get<CyclopsRoom>().Describe());

        ClearOutput();
        Clock.Run(true);
        Clock.Run(true);

        Assert.Equal(3, cyclops.Cyclowrath);
        Assert.DoesNotContain("agitated", ConsoleOut);

        ClearOutput();
        Execute("up");

        Assert.Same(Get<TreasureRoom>(), Location);

        ClearOutput();
        Execute("down");

        Assert.Same(Get<CyclopsRoom>(), Location);

        ClearOutput();
        Execute("east");

        Assert.Same(Get<StrangePassage>(), Location);

        ClearOutput();
        Execute("east");

        Assert.Same(Get<LivingRoom>(), Location);
        Assert.Contains("cyclops-shaped opening", Get<LivingRoom>().Describe());

        ClearOutput();
        Execute("west");

        Assert.Same(Get<StrangePassage>(), Location);
        Assert.Contains("cyclops sized", Get<StrangePassage>().Description);
    }

    [Fact]
    public void the_name_is_only_a_sailor_outside_his_room()
    {
        Location = Get<Kitchen>();

        Execute("ulysses");

        Assert.Contains("Wasn't he a sailor?", ConsoleOut);
        Assert.False(Get<Cyclops>().Fled);
        Assert.Same(Get<CyclopsRoom>(), Get<Cyclops>().Parent);
    }

    [Fact]
    public void the_name_does_nothing_once_the_water_has_put_him_to_sleep()
    {
        var cyclops = PutHimToSleep();

        Execute("odysseus");

        Assert.Contains("Wasn't he a sailor?", ConsoleOut);
        Assert.False(cyclops.Fled);
        Assert.True(cyclops.Asleep);
        Assert.Same(Get<CyclopsRoom>(), cyclops.Parent);
        Assert.DoesNotContain("cyclops-sized opening", Get<CyclopsRoom>().Describe());

        ClearOutput();
        Execute("east");

        Assert.Contains("east wall is solid rock", ConsoleOut);
        Assert.Same(Get<CyclopsRoom>(), Location);

        ClearOutput();
        Execute("up");

        Assert.Same(Get<TreasureRoom>(), Location);
    }

    [Fact]
    public void he_refuses_a_drink_until_he_has_eaten_the_peppers()
    {
        var cyclops = InTheCyclopsRoom();
        var bottle = Inv<GlassBottle>();
        bottle.Open = true;

        Execute("give water to cyclops");

        Assert.Contains("not thirsty", ConsoleOut);
        Assert.False(cyclops.Asleep);
        Assert.Same(bottle, Get<QuantityOfWater>().Parent);
        Assert.Same(player, bottle.Parent);
    }

    [Fact]
    public void the_peppers_and_a_drink_put_him_to_sleep()
    {
        var cyclops = InTheCyclopsRoom();

        FeedHotPeppers(cyclops);

        Assert.Equal(-1, cyclops.Cyclowrath);
        Assert.Contains("enflamed tongue", cyclops.Describe());

        var bottle = Inv<GlassBottle>();
        bottle.Open = true;
        Execute("give water to cyclops");

        Assert.Contains("falls fast asleep", ConsoleOut);
        Assert.True(cyclops.Asleep);
        Assert.False(cyclops.Fight);
        Assert.Null(Get<QuantityOfWater>().Parent);
        Assert.Same(Location, bottle.Parent);
        Assert.True(bottle.Open);
        Assert.Contains("sleeping blissfully", cyclops.Describe());

        ClearOutput();
        Execute("east");

        Assert.Contains("east wall is solid rock", ConsoleOut);

        ClearOutput();
        Execute("up");

        Assert.Same(Get<TreasureRoom>(), Location);
    }

    [Fact]
    public void he_drinks_from_the_bottle_itself()
    {
        var cyclops = InTheCyclopsRoom();
        FeedHotPeppers(cyclops);

        var bottle = Inv<GlassBottle>();
        Assert.False(bottle.Open);

        Execute("give bottle to cyclops");

        Assert.Contains("falls fast asleep", ConsoleOut);
        Assert.True(cyclops.Asleep);
        Assert.True(bottle.Open);
        Assert.Same(Location, bottle.Parent);
        Assert.Null(Get<QuantityOfWater>().Parent);
    }

    [Fact]
    public void garlic_and_anything_else_are_refused()
    {
        InTheCyclopsRoom();

        Inv<CloveOfGarlic>();
        Execute("give garlic to cyclops");

        Assert.Contains("there is a limit", ConsoleOut);
        Assert.Same(player, Get<CloveOfGarlic>().Parent);

        ClearOutput();
        Inv<Sword>();
        Execute("give sword to cyclops");

        Assert.Contains("not so stupid as to eat THAT", ConsoleOut);
        Assert.Same(player, Get<Sword>().Parent);
    }

    [Fact]
    public void feeding_him_mirrors_how_angry_he_already_is()
    {
        var cyclops = InTheCyclopsRoom();
        cyclops.Cyclowrath = 4;

        FeedHotPeppers(cyclops);

        Assert.Equal(-4, cyclops.Cyclowrath);
    }

    [Fact]
    public void waking_him_closes_the_stairs_again()
    {
        var cyclops = PutHimToSleep();

        Assert.Equal(-1, cyclops.Cyclowrath);

        Execute("wake cyclops");

        Assert.Contains("yawns and stares", ConsoleOut);
        Assert.False(cyclops.Asleep);
        Assert.True(cyclops.Fight);
        Assert.Equal(1, cyclops.Cyclowrath);
        Assert.Contains("eyeing you closely", cyclops.Describe());

        ClearOutput();
        Execute("up");

        Assert.Contains("doesn't look like he'll let you past", ConsoleOut);
        Assert.Same(Get<CyclopsRoom>(), Location);
    }

    [Fact]
    public void once_asleep_waiting_does_not_make_him_eat_you()
    {
        var cyclops = PutHimToSleep();
        var wrath = cyclops.Cyclowrath;

        for (var turn = 0; turn < 8; turn++)
        {
            Clock.Run(true);
        }

        Assert.Equal(wrath, cyclops.Cyclowrath);
        Assert.True(cyclops.Asleep);
        Assert.False(Flags.Dead);
        Assert.DoesNotContain("Just like Mom", ConsoleOut);
    }

    [Fact]
    public void provoking_him_counts_up_to_dinner()
    {
        var cyclops = InTheCyclopsRoom();
        Inv<Sword>();

        Execute("attack cyclops with sword");

        Assert.Contains("ignores your pitiful attempt", ConsoleOut);
        Assert.False(cyclops.Fight);
        Assert.Equal(0, cyclops.Cyclowrath);
        Assert.Same(player, Get<Sword>().Parent);

        AssertWrathThenDinner(0);
    }

    [Fact]
    public void a_poke_makes_him_dodge_and_start_the_same_count()
    {
        var cyclops = InTheCyclopsRoom();
        Inv<Sword>();

        Execute("poke cyclops with sword");

        Assert.Contains("as stupid as my father", ConsoleOut);
        Assert.Equal(0, cyclops.Cyclowrath);

        ClearOutput();
        Clock.Run(true);

        Assert.Equal(1, cyclops.Cyclowrath);
        Assert.Contains(Wrath[0], ConsoleOut);
    }

    [Fact]
    public void throwing_something_at_him_is_ignored_and_makes_him_angry()
    {
        var cyclops = InTheCyclopsRoom();
        var sword = Inv<Sword>();

        Execute("throw sword at cyclops");

        Assert.Contains("ignores your pitiful attempt", ConsoleOut);
        Assert.Same(Location, sword.Parent);

        ClearOutput();
        Clock.Run(true);

        Assert.Equal(1, cyclops.Cyclowrath);
        Assert.Contains(Wrath[0], ConsoleOut);
    }

    [Fact]
    public void without_a_drink_the_peppers_still_end_in_dinner()
    {
        var cyclops = InTheCyclopsRoom();

        FeedHotPeppers(cyclops);

        Assert.Equal(-1, cyclops.Cyclowrath);

        AssertWrathThenDinner(1);
    }

    [Fact]
    public void leaving_the_room_pauses_the_count()
    {
        var cyclops = InTheCyclopsRoom();
        cyclops.StartDaemon();

        Clock.Run(true);

        Assert.Equal(1, cyclops.Cyclowrath);

        ClearOutput();
        Execute("northwest");

        Assert.Same(Get<Maze8>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.Equal(1, cyclops.Cyclowrath);
        Assert.DoesNotContain("agitated", ConsoleOut);

        ClearOutput();
        Execute("southeast");

        Assert.Same(Get<CyclopsRoom>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.Equal(2, cyclops.Cyclowrath);
        Assert.Contains(Wrath[1], ConsoleOut);
    }

    [Fact]
    public void he_will_not_chat_be_taken_or_be_tied()
    {
        InTheCyclopsRoom();

        Execute("tell cyclops");
        Assert.Contains("prefers eating", ConsoleOut);

        ClearOutput();
        Execute("answer cyclops");
        Assert.Contains("prefers eating", ConsoleOut);

        ClearOutput();
        Execute("listen to cyclops");
        Assert.Contains("stomach rumbling", ConsoleOut);

        ClearOutput();
        Execute("examine cyclops");
        Assert.Contains("hungry cyclops", ConsoleOut);

        ClearOutput();
        Execute("wake cyclops");
        Assert.Contains("wide awake", ConsoleOut);

        ClearOutput();
        Execute("take cyclops");
        Assert.Contains("doesn't take kindly", ConsoleOut);

        ClearOutput();
        Inv<Rope>();
        Execute("tie rope to cyclops");
        Assert.Contains("fit to be tied", ConsoleOut);
        Assert.Same(player, Get<Rope>().Parent);
    }

    [Fact]
    public void a_sleeping_cyclops_cannot_be_talked_to()
    {
        PutHimToSleep();

        Execute("tell cyclops");
        Assert.Contains("fast asleep", ConsoleOut);

        ClearOutput();
        Execute("examine cyclops");
        Assert.Contains("very ugly one", ConsoleOut);
    }

    private Cyclops InTheCyclopsRoom()
    {
        Location = Get<CyclopsRoom>();
        ClearOutput();
        return Get<Cyclops>();
    }

    private void FeedHotPeppers(Cyclops cyclops)
    {
        Inv<Lunch>();
        Execute("give lunch to cyclops");

        Assert.Contains("hot peppers", ConsoleOut);
        Assert.Null(Get<Lunch>().Parent);
        Assert.True(cyclops.Cyclowrath < 0);

        ClearOutput();
    }

    private Cyclops PutHimToSleep()
    {
        var cyclops = InTheCyclopsRoom();
        FeedHotPeppers(cyclops);

        var bottle = Inv<GlassBottle>();
        bottle.Open = true;
        Execute("give water to cyclops");

        Assert.True(cyclops.Asleep);
        ClearOutput();
        return cyclops;
    }

    private void AssertWrathThenDinner(int firstMessage)
    {
        for (var i = firstMessage; i < Wrath.Length; i++)
        {
            ClearOutput();
            Clock.Run(true);
            Assert.Contains(Wrath[i], ConsoleOut);
        }

        var ex = Assert.Throws<DeathException>(() => Clock.Run(true));
        Assert.Contains("Just like Mom used to make", ex.Message);
    }
}
