using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class DamReservoirTests : BaseTestFixture
{
    public DamReservoirTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();

        // most of these rooms are dark
        var lantern = Inv<BrassLantern>();
        lantern.On = true;
        lantern.Light = true;
    }

    [Fact]
    public void high_water_blocks_both_shores_and_the_downstream_exit()
    {
        Location = Get<ReservoirSouth>();

        Execute("north");

        Assert.Contains("You would drown.", ConsoleOut);
        Assert.Same(Get<ReservoirSouth>(), Location);

        ClearOutput();
        Location = Get<ReservoirNorth>();

        Execute("south");

        Assert.Contains("You would drown.", ConsoleOut);
        Assert.Same(Get<ReservoirNorth>(), Location);

        ClearOutput();
        Location = Get<Reservoir>();

        Execute("down");

        Assert.Contains("The dam blocks your way.", ConsoleOut);
        Assert.Same(Get<Reservoir>(), Location);
    }

    [Fact]
    public void the_lake_cannot_be_swum_or_crossed_until_the_water_drops()
    {
        Location = Get<ReservoirSouth>();

        Execute("cross lake");
        Assert.Contains("It's too wide to cross.", ConsoleOut);

        ClearOutput();
        Execute("enter lake");
        Assert.Contains("You can't swim in this lake.", ConsoleOut);

        Flags.LowTide = true;
        ClearOutput();
        Execute("examine lake");
        Assert.Contains("There's not much lake left....", ConsoleOut);
    }

    [Fact]
    public void the_dam_and_the_shores_describe_each_water_state()
    {
        var dam = Get<Dam>().Describe();
        Assert.Contains("sluice gates on the dam are closed", dam);
        Assert.Contains("pouring over the top", dam);
        Assert.DoesNotContain("glowing serenely", dam);

        Flags.DamOpen = true;
        dam = Get<Dam>().Describe();
        Assert.Contains("water level behind the dam is still high", dam);

        Flags.LowTide = true;
        dam = Get<Dam>().Describe();
        Assert.Contains("water level behind the dam is low", dam);

        Flags.DamOpen = false;
        dam = Get<Dam>().Describe();
        Assert.Contains("level is rising quickly", dam);

        Flags.DamOpen = true;
        Assert.Contains("wide stream running through there", Get<ReservoirNorth>().Describe());
        Assert.Contains("wide stream running through the center", Get<ReservoirSouth>().Describe());
        Assert.Contains("large mud pile", Get<Reservoir>().Describe());

        Flags.LowTide = false;
        Assert.Contains("falling rapidly", Get<ReservoirNorth>().Describe());
        Assert.Contains("dropping at a rapid rate", Get<ReservoirSouth>().Describe());
        Assert.Contains("You are on the lake", Get<Reservoir>().Describe());

        Flags.DamOpen = false;
        Flags.LowTide = true;
        Assert.Contains("before long it will be impossible to cross", Get<ReservoirNorth>().Describe());
        Assert.Contains("rising quickly", Get<ReservoirSouth>().Describe());

        Flags.LowTide = false;
        Assert.Contains("north of a large lake", Get<ReservoirNorth>().Describe());
        Assert.Contains("far too deep and wide for crossing", Get<ReservoirSouth>().Describe());
    }

    [Fact]
    public void the_yellow_button_arms_the_bolt_and_the_brown_button_disarms_it()
    {
        Location = Get<MaintenanceRoom>();

        Execute("push yellow button");

        Assert.Contains("Click.", ConsoleOut);
        Assert.True(Flags.Gate);
        Assert.Contains("glowing serenely", Get<Dam>().Describe());

        ClearOutput();
        Execute("push brown button");

        Assert.Contains("Click.", ConsoleOut);
        Assert.False(Flags.Gate);
        Assert.DoesNotContain("glowing serenely", Get<Dam>().Describe());
    }

    [Fact]
    public void the_red_button_toggles_the_control_room_lights()
    {
        var room = Get<MaintenanceRoom>();
        Assert.False(room.Light);
        Location = room;

        Execute("push red button");

        Assert.Contains("come on", ConsoleOut);
        Assert.True(room.Light);

        ClearOutput();
        Execute("push red button");

        Assert.Contains("shut off", ConsoleOut);
        Assert.False(room.Light);
    }

    [Fact]
    public void the_bolt_needs_the_wrench_and_an_armed_gate()
    {
        Location = Get<Dam>();

        Execute("turn bolt");
        Assert.Contains("The bolt won't turn using your hands.", ConsoleOut);

        ClearOutput();
        Inv<Screwdriver>();
        Execute("turn bolt with screwdriver");
        Assert.Contains("The bolt won't turn using the screwdriver.", ConsoleOut);

        ClearOutput();
        Inv<Wrench>();
        Execute("turn bolt with wrench");
        Assert.Contains("The bolt won't turn with your best effort.", ConsoleOut);
        Assert.False(Flags.DamOpen);
    }

    [Fact]
    public void opening_the_gates_drops_the_reservoir_after_eight_turns()
    {
        OpenGates();

        Assert.Contains("The sluice gates open and water pours through the dam.", ConsoleOut);
        Assert.True(Flags.DamOpen);
        Assert.False(Flags.LowTide);
        Assert.Equal(8, Clock.Ticks(Get<Dam>().LowerWater));
        Assert.Equal(0, Clock.Ticks(Get<Dam>().RisingWater));
        Assert.True(Get<TrunkOfJewels>().Concealed);

        Location = Get<ReservoirSouth>();
        ClearOutput();
        Execute("north");
        Assert.Contains("You would drown.", ConsoleOut);

        ClearOutput();
        Tick(8);

        Assert.False(Flags.LowTide);
        Assert.DoesNotContain("quite low", ConsoleOut);

        Clock.Run(true);

        Assert.True(Flags.LowTide);
        Assert.True(Get<Reservoir>().DryLand);
        Assert.False(Get<Reservoir>().WaterRoom);
        Assert.False(Get<TrunkOfJewels>().Concealed);
        Assert.Contains("you might be able to cross", ConsoleOut);

        ClearOutput();
        Execute("north");

        Assert.Same(Get<Reservoir>(), Location);
        Assert.Contains("large mud pile", ConsoleOut);
        Assert.Contains("bulging with jewels", ConsoleOut);
    }

    [Fact]
    public void the_trunk_is_taken_from_the_mud_and_buried_again_if_left_behind()
    {
        DropTheWater();
        Location = Get<Reservoir>();
        var trunk = Get<TrunkOfJewels>();

        Execute("take trunk");

        Assert.Contains("Taken.", ConsoleOut);
        Assert.Same(player, trunk.Parent);
        Assert.Equal(15, State.Score);
        Assert.Equal(0, trunk.TakeValue);

        Location = Get<Dam>();
        Get<Dam>().RisingWater();

        Assert.False(trunk.Concealed);
        Assert.Same(player, trunk.Parent);
        Assert.False(Flags.LowTide);

        Get<Dam>().LowerWater();
        trunk.Move(Get<Reservoir>());
        Location = Get<Dam>();
        Get<Dam>().RisingWater();

        Assert.True(trunk.Concealed);

        Location = Get<Reservoir>();
        ClearOutput();
        Execute("take trunk");
        Assert.Contains("You can't see any trunk here!", ConsoleOut);
    }

    [Fact]
    public void closing_the_gates_cancels_the_drain_and_raises_the_water_later()
    {
        OpenGates();
        ClearOutput();

        Execute("turn bolt with wrench");

        Assert.Contains("water starts to collect behind the dam", ConsoleOut);
        Assert.False(Flags.DamOpen);
        Assert.False(Flags.LowTide);
        Assert.Equal(8, Clock.Ticks(Get<Dam>().RisingWater));
        Assert.Equal(0, Clock.Ticks(Get<Dam>().LowerWater));

        Location = Get<ReservoirSouth>();
        ClearOutput();
        Clock.Run(true);

        Assert.False(Flags.LowTide);
        Assert.DoesNotContain("quite low", ConsoleOut);
        Assert.DoesNotContain("quieter now", ConsoleOut);

        Tick(7);
        Assert.False(Flags.LowTide);

        Clock.Run(true);

        Assert.False(Flags.LowTide);
        Assert.False(Get<Reservoir>().DryLand);
        Assert.True(Get<Reservoir>().WaterRoom);
        Assert.Contains("impossible to cross", ConsoleOut);

        ClearOutput();
        Execute("north");
        Assert.Contains("You would drown.", ConsoleOut);
    }

    [Fact]
    public void standing_in_the_rising_basin_warns_you_and_then_kills_you()
    {
        DropTheWater();
        Flags.DamOpen = false;
        Location = Get<Reservoir>();
        var trunk = Get<TrunkOfJewels>();

        Execute("take trunk");

        Assert.Contains("rising rapidly", ConsoleOut);
        Assert.Contains("quite perilous", ConsoleOut);
        Assert.Same(Get<Reservoir>(), trunk.Parent);

        ClearOutput();
        Execute("south");
        Assert.Same(Get<ReservoirSouth>(), Location);

        Location = Get<Reservoir>();
        var death = Assert.Throws<DeathException>(() => Get<Dam>().RisingWater());

        Assert.Contains("rising river", death.Message);
        Assert.Contains("Flood Control Dam #3", death.Message);
        Assert.False(Flags.LowTide);
        Assert.False(Get<Reservoir>().DryLand);
    }

    [Fact]
    public void the_boat_lifts_when_the_basin_fills_and_grounds_when_it_drains()
    {
        DropTheWater();
        var reservoir = Get<Reservoir>();
        var boat = Get<MagicBoat>();
        boat.Move(reservoir);
        player.Move(boat);

        Get<Dam>().RisingWater();

        Assert.Contains("now floating on the reservoir", ConsoleOut);
        Assert.False(Flags.LowTide);
        Assert.True(reservoir.WaterRoom);
        Assert.Same(boat, player.Parent);
        Assert.Same(reservoir, boat.Parent);

        ClearOutput();
        Get<Dam>().LowerWater();

        Assert.Contains("sinks into the mud", ConsoleOut);
        Assert.True(Flags.LowTide);
        Assert.True(reservoir.DryLand);
        Assert.Same(boat, player.Parent);
    }

    [Fact]
    public void the_canyon_announces_the_water_and_the_loud_room_throws_you_out()
    {
        Location = Get<DeepCanyon>();

        Get<Dam>().LowerWater();
        Assert.Contains("quieter now", ConsoleOut);

        Flags.DamOpen = true;
        ClearOutput();
        Get<Dam>().RisingWater();
        Assert.Contains("flowing water, starts to come from below", ConsoleOut);
        Assert.Same(Get<DeepCanyon>(), Location);
        Assert.Contains("loud roaring sound", Get<DeepCanyon>().Describe());

        Flags.DamOpen = false;
        Flags.LowTide = true;
        Assert.DoesNotContain("from below", Get<DeepCanyon>().Describe());

        var loud = Get<LoudRoom>();
        Location = loud;
        State.Lit = false;
        Flags.GrueRepellent = true;
        Flags.DamOpen = true;
        Flags.LowTide = false;
        ClearOutput();

        Assert.False(loud.Initial());
        Assert.Contains("unbearably loud", ConsoleOut);
        Assert.True(Location is DampCave or RoundRoom or DeepCanyon);

        Flags.DamOpen = false;
        Flags.LowTide = false;
        Location = loud;
        ClearOutput();
        Assert.True(loud.Initial());
        Assert.Same(loud, Location);
        Assert.DoesNotContain("unbearably loud", ConsoleOut);

        ClearOutput();
        Get<Dam>().RisingWater();
        Assert.Contains("alarmingly loud roaring sound", ConsoleOut);
        Assert.Contains("scramble away", ConsoleOut);
        Assert.True(Location is DampCave or RoundRoom or DeepCanyon);
    }

    [Fact]
    public void the_panel_and_the_gates_cannot_be_worked_by_hand()
    {
        Location = Get<Dam>();

        Execute("take bolt");
        Assert.Contains("integral part of the control panel", ConsoleOut);

        ClearOutput();
        Execute("take bubble");
        Assert.Contains("integral part of the control panel", ConsoleOut);

        ClearOutput();
        Execute("open gate");
        Assert.Contains("Sounds reasonable, but this isn't how.", ConsoleOut);

        ClearOutput();
        Execute("close dam");
        Assert.Contains("Sounds reasonable, but this isn't how.", ConsoleOut);

        ClearOutput();
        Execute("fix dam with hands");
        Assert.Contains("little Dutch boy", ConsoleOut);

        ClearOutput();
        Inv<Wrench>();
        Execute("fix dam with wrench");
        Assert.Contains("Do you know how big this dam is?", ConsoleOut);
    }

    [Fact]
    public void glue_does_not_make_the_bolt_easier_to_turn()
    {
        Inv<Tube>();
        Location = Get<Dam>();

        Execute("grease bolt with tube");

        Assert.Contains("glue, not oil", ConsoleOut);
        Assert.False(Flags.DamOpen);
        Assert.False(Flags.Gate);
    }

    [Fact]
    public void the_blue_button_floods_the_control_room_until_the_gunk_stops_it()
    {
        var room = Get<MaintenanceRoom>();
        Location = room;

        Execute("push blue button");

        Assert.Contains("a leak has occurred", ConsoleOut);
        Assert.Equal(1, room.LeakSprung);
        Assert.False(Get<Leak>().Concealed);

        ClearOutput();
        Clock.Run(true);
        Assert.Contains("up to your ankles", ConsoleOut);

        ClearOutput();
        Execute("push blue button");
        Assert.Contains("jammed", ConsoleOut);

        ClearOutput();
        Execute("take tube");
        Execute("open tube");
        Execute("squeeze tube");
        Assert.Contains("oozes into your hand", ConsoleOut);
        Assert.Same(player, Get<ViscousMaterial>().Parent);

        ClearOutput();
        Execute("put gunk on leak");

        Assert.Contains("stop the leak in the dam", ConsoleOut);
        Assert.Equal(65535, room.LeakSprung);

        ClearOutput();
        Clock.Run(true);
        Assert.DoesNotContain("water level here is now", ConsoleOut);
    }

    [Fact]
    public void staying_in_the_flooded_control_room_drowns_you()
    {
        Location = Get<MaintenanceRoom>();
        Execute("push blue button");
        ClearOutput();

        DeathException death = null;

        for (var turn = 0; turn < 20 && death == null; turn++)
        {
            try
            {
                Clock.Run(true);
            }
            catch (DeathException caught)
            {
                death = caught;
            }
        }

        Assert.NotNull(death);
        Assert.Contains("drowned yourself", death.Message);
        Assert.Contains("cannot be entered", Get<MaintenanceRoom>().Description);
    }

    private void OpenGates()
    {
        Location = Get<MaintenanceRoom>();
        Execute("push yellow button");

        Inv<Wrench>();
        Location = Get<Dam>();
        ClearOutput();
        Execute("turn bolt with wrench");
    }

    private void DropTheWater()
    {
        OpenGates();
        Tick(9);
        Assert.True(Flags.LowTide);
        ClearOutput();
    }

    private static void Tick(int turns)
    {
        for (var i = 0; i < turns; i++)
        {
            Clock.Run(true);
        }
    }
}
