using Zork1.Library;
using Zork1.Melee;
using Zork1.Rooms;
using Zork1.Scenic;
using Zork1.Things;

namespace Tests.Scenarios;

public class BoatTests : BaseTestFixture
{
    public BoatTests()
    {
        Clock.Interrupt<FightDaemon>();
        Clock.Interrupt<Sword>();
        Clock.Interrupt<Thief>();
        Flags.AlwaysLit = true;
    }

    [Fact]
    public void the_pile_is_at_the_dam_and_the_pump_is_north_of_the_reservoir()
    {
        Location = Get<DamBase>();

        Execute("look");

        Assert.Contains("folded pile of plastic", ConsoleOut);
        Assert.Contains("small valve", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
        Assert.True(Get<MagicBoat>().Deflated);
        Assert.Null(Get<MagicBoat>().Parent);

        ClearOutput();
        Location = Get<ReservoirNorth>();

        Execute("look");

        Assert.Contains("hand-held air pump", ConsoleOut);
        Assert.Same(Get<ReservoirNorth>(), Get<AirPump>().Parent);
    }

    [Fact]
    public void the_pile_must_be_on_the_ground_to_inflate()
    {
        AtThePile();
        Execute("take pile");
        ClearOutput();

        Execute("inflate pile with pump");

        Assert.Contains("must be on the ground to be inflated", ConsoleOut);
        Assert.Same(player, Get<PileOfPlastic>().Parent);
        Assert.True(Get<MagicBoat>().Deflated);
        Assert.Null(Get<MagicBoat>().Parent);
    }

    [Fact]
    public void lungs_cannot_inflate_the_pile()
    {
        AtThePile();

        Execute("blow in pile");

        Assert.Contains("enough lung power to inflate it", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
        Assert.Null(Get<MagicBoat>().Parent);
    }

    [Fact]
    public void only_the_pump_inflates_it()
    {
        AtThePile();
        Inv<Screwdriver>();

        Execute("inflate pile with screwdriver");

        Assert.Contains("With a screwdriver? Surely you jest!", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
        Assert.Null(Get<MagicBoat>().Parent);
    }

    [Fact]
    public void pumping_without_the_pump_is_unclear()
    {
        Location = Get<DamBase>();

        Execute("pump up pile");

        Assert.Contains("It's really not clear how.", ConsoleOut);
        Assert.Null(Get<MagicBoat>().Parent);

        Inv<Screwdriver>();
        ClearOutput();

        Execute("pump up pile with screwdriver");

        Assert.Contains("Pump it up with a screwdriver?", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
    }

    [Theory]
    [InlineData("inflate boat with pump")]
    [InlineData("pump up boat")]
    public void the_pump_inflates_the_pile_and_shows_the_label(string command)
    {
        AtThePile();

        Execute(command);

        Assert.Contains("inflates and appears seaworthy", ConsoleOut);
        Assert.Contains("tan label is lying inside the boat", ConsoleOut);
        Assert.False(Get<MagicBoat>().Deflated);
        Assert.Same(Get<DamBase>(), Get<MagicBoat>().Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
        Assert.Same(Get<MagicBoat>(), Get<TanLabel>().Parent);
        Assert.False(Get<TanLabel>().Visited);
    }

    [Fact]
    public void the_label_tells_you_to_launch_and_land()
    {
        InflateHere();

        Execute("read label");

        Assert.Contains("FROBOZZ MAGIC BOAT COMPANY", ConsoleOut);
        Assert.Contains("Hello, Sailor!", ConsoleOut);
        Assert.Contains("say ~Launch~", ConsoleOut);
        Assert.Contains("say ~Land~", ConsoleOut);
        Assert.Contains("(Taken)", ConsoleOut);
        Assert.True(Get<TanLabel>().Visited);
        Assert.Same(player, Get<TanLabel>().Parent);
    }

    [Fact]
    public void taking_the_label_hides_it_on_the_next_inflate()
    {
        InflateHere();
        Execute("take label");
        Execute("deflate boat");
        ClearOutput();

        Execute("inflate boat with pump");

        Assert.Contains("appears seaworthy", ConsoleOut);
        Assert.DoesNotContain("tan label is lying inside", ConsoleOut);
        Assert.True(Get<TanLabel>().Visited);
        Assert.Same(player, Get<TanLabel>().Parent);
        Assert.False(Get<MagicBoat>().Deflated);
    }

    [Fact]
    public void more_air_would_burst_the_inflated_boat()
    {
        Location = Get<DamBase>();
        var boat = InflateHere();

        Execute("inflate boat with pump");

        Assert.Contains("probably burst it", ConsoleOut);
        Assert.False(boat.Deflated);
        Assert.Same(Get<DamBase>(), boat.Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void the_pile_will_not_deflate()
    {
        AtThePile();

        Execute("deflate pile");

        Assert.Contains("Come on, now!", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void you_cannot_deflate_the_boat_while_you_are_in_it()
    {
        var boat = BoardedAt<DamBase>();

        Execute("deflate boat");

        Assert.Contains("can't deflate the boat while you're in it", ConsoleOut);
        Assert.False(boat.Deflated);
        Assert.Same(boat, player.Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void the_boat_must_be_on_the_ground_to_deflate()
    {
        InflateHere();
        Execute("take boat");
        ClearOutput();

        Execute("deflate boat");

        Assert.Contains("must be on the ground to be deflated", ConsoleOut);
        Assert.Same(player, Get<MagicBoat>().Parent);
        Assert.False(Get<MagicBoat>().Deflated);
        Assert.Null(Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void deflating_it_on_the_ground_leaves_the_pile()
    {
        Location = Get<DamBase>();
        var boat = InflateHere();

        Execute("deflate boat");

        Assert.Contains("The boat deflates.", ConsoleOut);
        Assert.True(boat.Deflated);
        Assert.Null(boat.Parent);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void launch_requires_you_to_be_in_the_boat()
    {
        Location = Get<DamBase>();
        InflateHere();

        Execute("launch boat");

        Assert.Contains("You're not in the boat!", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
        Assert.Same(Get<DamBase>(), player.Parent);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void launch_away_from_the_water_does_nothing()
    {
        Location = Get<Kitchen>();
        var boat = InflateHere();
        Execute("board boat");
        ClearOutput();

        Execute("launch boat");

        Assert.Equal("", ConsoleOut.Trim());
        Assert.Same(Get<Kitchen>(), Location);
        Assert.Same(boat, player.Parent);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_dam_launches_onto_the_quiet_reach()
    {
        LaunchFrom<DamBase>();

        Assert.Contains("vicinity of the Dam", ConsoleOut);
        Assert.Same(Get<River4>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(4, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_south_cliff_launches_into_the_valley()
    {
        LaunchFrom<Beach2>();

        Assert.Contains("descends here into a valley", ConsoleOut);
        Assert.Same(Get<River2>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(3, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_north_cliff_and_the_sandy_beach_launch_beside_the_buoy()
    {
        LaunchFrom<Beach1>();

        Assert.Contains("red buoy", ConsoleOut);
        Assert.Same(Get<FrigidRiver>(), Location);
        Assert.Equal(2, Clock.Ticks(Get<River>().RiverDaemon));

        ClearOutput();
        LaunchFrom<SandyBeach>();

        Assert.Contains("red buoy", ConsoleOut);
        Assert.Same(Get<FrigidRiver>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(2, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_shore_launches_onto_the_last_reach()
    {
        LaunchFrom<Shore>();

        Assert.Contains("nearly unbearable", ConsoleOut);
        Assert.Same(Get<River1>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(1, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_buoy_can_be_taken_from_the_boat()
    {
        BoardedAt<FrigidRiver>();

        Execute("take buoy");

        Assert.Contains("something funny about the feel of the buoy", ConsoleOut);
        Assert.Same(player, Get<RedBuoy>().Parent);
        Assert.Same(Get<FrigidRiver>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_current_carries_you_to_the_last_landing_and_then_the_falls()
    {
        LaunchFrom<DamBase>();
        ClearOutput();

        Tick(4);

        Assert.Same(Get<River4>(), Location);
        Assert.DoesNotContain("downstream", ConsoleOut);

        ClearOutput();
        Clock.Run(true);

        Assert.Contains("carries you downstream", ConsoleOut);
        Assert.Same(Get<River3>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        Tick(3);
        Assert.Same(Get<River3>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.Contains("carries you downstream", ConsoleOut);
        Assert.Same(Get<River2>(), Location);

        Tick(2);
        Assert.Same(Get<River2>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.Contains("carries you downstream", ConsoleOut);
        Assert.Same(Get<FrigidRiver>(), Location);
        Assert.Contains("red buoy", ConsoleOut);

        Tick(1);
        Assert.Same(Get<FrigidRiver>(), Location);

        ClearOutput();
        Clock.Run(true);

        Assert.Contains("carries you downstream", ConsoleOut);
        Assert.Contains("nearly unbearable", ConsoleOut);
        Assert.Same(Get<River1>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        ClearOutput();
        var falls = Assert.Throws<DeathException>(() => Clock.Run(true));

        Assert.Contains("unfriendly rocks", falls.Message);
        Assert.Same(Get<River1>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void steering_downstream_from_the_frigid_river_reaches_the_landing()
    {
        BoardedAt<FrigidRiver>();

        Execute("down");

        Assert.Contains("nearly unbearable", ConsoleOut);
        Assert.Same(Get<River1>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_shore_current_meets_the_falls_on_the_second_tick()
    {
        LaunchFrom<Shore>();
        ClearOutput();

        Clock.Run(true);

        Assert.Same(Get<River1>(), Location);
        Assert.DoesNotContain("downstream", ConsoleOut);

        var falls = Assert.Throws<DeathException>(() => Clock.Run(true));

        Assert.Contains("unfriendly rocks", falls.Message);
        Assert.Same(Get<River1>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void landing_stops_the_current()
    {
        LaunchFrom<DamBase>();
        ClearOutput();

        Execute("west");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        ClearOutput();
        Tick(4);
        Clock.Run(true);

        Assert.DoesNotContain("downstream", ConsoleOut);
        Assert.DoesNotContain("unfriendly rocks", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_downstream_reaches_keep_you_in_the_boat()
    {
        LightTheLamp();
        Flags.AlwaysLit = false;
        LaunchFrom<DamBase>();
        ClearOutput();
        Tick(4);

        Clock.Run(true);

        Assert.Contains("carries you downstream", ConsoleOut);
        Assert.Contains("turns a corner", ConsoleOut);
        Assert.DoesNotContain("dark place", ConsoleOut);
        Assert.Same(Get<River3>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_quiet_reach_lands_west_and_refuses_the_cliffs()
    {
        BoardedAt<River4>();

        Execute("east");

        Assert.Contains("White Cliffs prevent your landing here", ConsoleOut);
        Assert.Same(Get<River4>(), Location);

        ClearOutput();
        Execute("land");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_bend_has_nowhere_to_land()
    {
        BoardedAt<River3>();

        Execute("land");

        Assert.Contains("no safe landing spot here", ConsoleOut);
        Assert.Same(Get<River3>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Contains("steer away from the rocks", ConsoleOut);
        Assert.Same(Get<River3>(), Location);

        ClearOutput();
        Execute("east");

        Assert.Contains("White Cliffs prevent your landing here", ConsoleOut);
        Assert.Same(Get<River3>(), Location);

        ClearOutput();
        Execute("down");

        Assert.Same(Get<River2>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_valley_lands_on_the_south_beach()
    {
        BoardedAt<River2>();

        Execute("land");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<Beach2>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void saying_land_on_the_frigid_river_does_not_pick_a_shore()
    {
        BoardedAt<FrigidRiver>();

        Execute("land");

        Assert.Contains("land either to the east or the west", ConsoleOut);
        Assert.Same(Get<FrigidRiver>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<Beach1>(), Location);

        ClearOutput();
        BoardedAt<FrigidRiver>();

        Execute("east");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<SandyBeach>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void the_last_reach_lands_on_the_shore()
    {
        BoardedAt<River1>();

        Execute("land");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<Shore>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        ClearOutput();
        BoardedAt<River1>();

        Execute("down");

        Assert.Contains("You can't go that way.", ConsoleOut);
        Assert.Same(Get<River1>(), Location);
    }

    [Fact]
    public void upstream_is_not_a_way_out()
    {
        BoardedAt<River2>();

        Execute("up");

        Assert.Contains("You cannot go upstream due to strong currents.", ConsoleOut);
        Assert.Same(Get<River2>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void a_landing_can_be_stepped_onto_without_the_boat()
    {
        Location = Get<River4>();

        Execute("west");

        Assert.Contains("Flood Control Dam", ConsoleOut);
        Assert.DoesNotContain("without a vehicle", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
    }

    [Fact]
    public void the_lowered_lake_warns_you_off_on_foot()
    {
        Flags.LowTide = true;
        Location = Get<ReservoirSouth>();

        Execute("north");

        Assert.Contains("rising rapidly", ConsoleOut);
        Assert.Contains("quite perilous", ConsoleOut);
        Assert.Same(Get<ReservoirSouth>(), Location);
    }

    [Fact]
    public void the_boat_can_enter_the_lowered_lake()
    {
        Flags.LowTide = true;
        BoardedAt<ReservoirSouth>();

        Execute("north");

        Assert.DoesNotContain("rising rapidly", ConsoleOut);
        Assert.DoesNotContain("without a vehicle", ConsoleOut);
        Assert.Same(Get<Reservoir>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));
    }

    [Fact]
    public void the_boat_cannot_leave_dry_ground()
    {
        BoardedAt<DamBase>();

        Execute("north");

        Assert.Contains("can't go there in a magic boat", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void you_can_step_out_on_shore_but_not_on_the_water()
    {
        BoardedAt<River4>();

        Execute("disembark boat");

        Assert.Contains("getting out here would be fatal", ConsoleOut);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        ClearOutput();
        Execute("west");
        ClearOutput();

        Execute("disembark boat");

        Assert.Contains("on your own feet again", ConsoleOut);
        Assert.Same(Get<DamBase>(), player.Parent);
        Assert.Same(Get<DamBase>(), Get<MagicBoat>().Parent);
    }

    [Fact]
    public void boarding_with_a_weapon_leaves_a_punctured_boat()
    {
        Location = Get<DamBase>();
        InflateHere();
        Inv<Sword>();

        Execute("board boat");

        Assert.Contains("Something sharp seems to have slipped and punctured the boat", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Null(Get<MagicBoat>().Parent);
        Assert.Same(Get<DamBase>(), player.Parent);
        Assert.Same(player, Get<Sword>().Parent);
        Assert.False(Get<MagicBoat>().Deflated);
    }

    [Fact]
    public void breaking_the_boat_with_a_weapon_leaves_it_punctured()
    {
        Location = Get<DamBase>();
        var boat = InflateHere();
        Inv<Sword>();

        Execute("break boat with sword");

        Assert.Contains("didn't agree with the boat", ConsoleOut);
        Assert.DoesNotContain("You have died", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Null(boat.Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
        Assert.Same(player, Get<Sword>().Parent);
        Assert.Same(Get<DamBase>(), player.Parent);
    }

    [Fact]
    public void dropping_a_weapon_while_aboard_punctures_it()
    {
        var boat = BoardedAt<DamBase>();
        Inv<Sword>();

        Execute("drop sword");

        Assert.Contains("the sword didn't agree with the boat", ConsoleOut);
        Assert.Null(boat.Parent);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Same(Get<DamBase>(), player.Parent);
    }

    [Fact]
    public void other_things_can_be_dropped_aboard()
    {
        var boat = BoardedAt<DamBase>();
        Inv<Lunch>();

        Execute("drop lunch");

        Assert.Contains("Dropped.", ConsoleOut);
        Assert.Same(boat, Get<Lunch>().Parent);
        Assert.Same(boat, player.Parent);
    }

    [Fact]
    public void you_can_still_fill_a_bottle_from_the_boat()
    {
        BoardedAt<DamBase>();
        Inv<GlassBottle>().Open = true;

        Execute("fill bottle");

        Assert.DoesNotContain("burst", ConsoleOut);
    }

    [Fact]
    public void puncturing_the_boat_while_aboard_on_shore_leaves_you_on_foot()
    {
        var boat = BoardedAt<DamBase>();
        Inv<Sword>();

        Execute("put sword in boat");

        Assert.Contains("didn't agree with the boat", ConsoleOut);
        Assert.DoesNotContain("You have died", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Null(boat.Parent);
        Assert.Same(Get<DamBase>(), player.Parent);
        Assert.Same(player, Get<Sword>().Parent);
    }

    [Fact]
    public void puncturing_the_boat_while_aboard_on_the_water_goes_over_the_falls()
    {
        BoardedAt<River4>();
        Inv<Sword>();

        Execute("put sword in boat");

        Assert.Contains("didn't agree with the boat", ConsoleOut);
        Assert.Contains("fierce currents of the Frigid River", ConsoleOut);
        Assert.Contains("You have died", ConsoleOut);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Same(Get<River4>(), Get<PuncturedBoat>().Parent);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void puncturing_the_boat_on_the_water_goes_over_the_falls()
    {
        Location = Get<River4>();
        InflateHere();
        Inv<Sword>();
        ClearOutput();

        Execute("break boat with sword");

        Assert.Contains("didn't agree with the boat", ConsoleOut);
        Assert.Contains("fierce currents of the Frigid River", ConsoleOut);
        Assert.Contains("You have died", ConsoleOut);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Same(Get<River4>(), Get<PuncturedBoat>().Parent);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void the_punctured_boat_will_not_inflate()
    {
        PunctureByBoarding();

        Execute("inflate boat with pump");

        Assert.Contains("some moron punctured it", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Null(Get<MagicBoat>().Parent);
    }

    [Fact]
    public void gunk_repairs_the_punctured_boat_and_stays_in_hand()
    {
        PunctureByBoarding();
        Inv<ViscousMaterial>();

        Execute("fix boat with gunk");

        Assert.Contains("The boat is repaired.", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
        Assert.Null(Get<PuncturedBoat>().Parent);
        Assert.Same(player, Get<ViscousMaterial>().Parent);
    }

    [Fact]
    public void putting_the_gunk_in_the_wreck_also_repairs_it()
    {
        PunctureByBoarding();
        Inv<ViscousMaterial>();

        Execute("put gunk in boat");

        Assert.Contains("The boat is repaired.", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PileOfPlastic>().Parent);
        Assert.Same(player, Get<ViscousMaterial>().Parent);
    }

    [Fact]
    public void grease_does_not_repair_the_wreck()
    {
        PunctureByBoarding();
        Inv<ViscousMaterial>();

        Execute("grease boat with gunk");

        Assert.Contains("isn't a lubricant", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        Assert.Same(player, Get<ViscousMaterial>().Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void the_wrong_tool_does_not_repair_it()
    {
        PunctureByBoarding();
        Inv<Screwdriver>();

        Execute("fix boat with screwdriver");

        Assert.Contains("With a screwdriver?", ConsoleOut);
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
    }

    [Fact]
    public void the_closed_tube_keeps_the_gunk()
    {
        Location = Get<MaintenanceRoom>();

        Execute("squeeze tube");

        Assert.Contains("The tube is closed.", ConsoleOut);
        Assert.Same(Get<Tube>(), Get<ViscousMaterial>().Parent);
    }

    [Fact]
    public void the_cliff_path_is_too_narrow_right_after_you_inflate()
    {
        Location = Get<Beach2>();
        var boat = InflateHere();

        Execute("south");

        Assert.Contains("The path is too narrow.", ConsoleOut);
        Assert.Same(Get<Beach2>(), Location);
        Assert.False(boat.Deflated);
        Assert.Same(Get<Beach2>(), boat.Parent);
    }

    [Fact]
    public void a_command_on_the_beach_treats_the_inflated_boat_as_deflated()
    {
        Location = Get<Beach2>();
        var boat = InflateHere();

        Execute("look");

        Assert.True(boat.Deflated);
        Assert.Same(Get<Beach2>(), boat.Parent);

        ClearOutput();
        Execute("south");

        Assert.DoesNotContain("too narrow", ConsoleOut);
        Assert.Same(Get<Beach1>(), Location);
        Assert.Same(Get<Beach2>(), boat.Parent);
    }

    [Fact]
    public void the_inflated_boat_cannot_be_carried_along_the_cliffs()
    {
        Location = Get<Beach2>();
        var boat = InflateHere();

        Execute("take boat");
        Assert.Same(player, boat.Parent);

        Execute("south");
        Assert.Contains("The path is too narrow.", ConsoleOut);
        Assert.Same(Get<Beach2>(), Location);

        Execute("look");
        Assert.False(boat.Deflated);

        Execute("west");
        Assert.Same(Get<Beach2>(), Location);
    }

    [Fact]
    public void the_damp_cave_crack_stays_shut_until_the_boat_is_deflated()
    {
        Location = Get<DampCave>();
        var boat = InflateHere();

        Execute("look");

        Assert.False(boat.Deflated);

        ClearOutput();
        Execute("east");

        Assert.Contains("The path is too narrow.", ConsoleOut);
        Assert.Same(Get<DampCave>(), Location);

        ClearOutput();
        Execute("south");

        Assert.Contains("too narrow for most insects", ConsoleOut);
        Assert.Same(Get<DampCave>(), Location);

        ClearOutput();
        Execute("west");

        Assert.Same(Get<LoudRoom>(), Location);

        ClearOutput();
        Location = Get<DampCave>();
        Execute("deflate boat");

        Assert.Contains("The boat deflates.", ConsoleOut);
        Assert.True(boat.Deflated);

        ClearOutput();
        Execute("east");

        Assert.Same(Get<Beach2>(), Location);
        Assert.Same(Get<DampCave>(), Get<PileOfPlastic>().Parent);
    }

    [Fact]
    public void boarding_with_a_weapon_in_the_cave_leaves_the_crack_shut()
    {
        Location = Get<DampCave>();
        InflateHere();
        Inv<Sword>();

        Execute("board boat");

        Assert.Contains("punctured the boat", ConsoleOut);
        Assert.False(Get<MagicBoat>().Deflated);
        Assert.Same(Get<DampCave>(), Get<PuncturedBoat>().Parent);

        ClearOutput();
        Execute("east");

        Assert.Contains("The path is too narrow.", ConsoleOut);
        Assert.Same(Get<DampCave>(), Location);
    }

    [Fact]
    public void the_river_talks_you_out_of_a_swim()
    {
        Location = Get<DamBase>();

        Execute("enter river");

        Assert.Contains("wide and dangerous", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);

        ClearOutput();
        Execute("dive in river");

        Assert.Contains("wide and dangerous", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);

        ClearOutput();
        Execute("swim");

        Assert.Contains("Go jump in a lake!", ConsoleOut);
        Assert.Same(Get<DamBase>(), Location);
    }

    [Fact]
    public void a_flammable_object_floats_and_then_sinks()
    {
        Location = Get<DamBase>();
        InflateHere();
        Execute("take label");
        ClearOutput();

        Execute("put label in river");

        Assert.Contains("floats for a moment, then sinks", ConsoleOut);
        Assert.Null(Get<TanLabel>().Parent);
    }

    [Fact]
    public void anything_else_thrown_in_the_river_is_lost()
    {
        AtThePile();
        Inv<Sword>();

        Execute("put sword in river");

        Assert.Contains("gone forever", ConsoleOut);
        Assert.Null(Get<Sword>().Parent);
        Assert.Same(Get<DamBase>(), Location);
    }

    [Fact]
    public void putting_yourself_in_the_river_drowns_you()
    {
        AtThePile();

        Execute("put me in river");

        Assert.Contains("then you drown", ConsoleOut);
        Assert.Contains("You have died", ConsoleOut);
        Assert.Same(Get<Forest1>(), Location);
        Assert.Equal(1, State.Deaths);
    }

    [Fact]
    public void the_boat_should_be_launched_instead_of_thrown_in()
    {
        Location = Get<DamBase>();
        InflateHere();
        Execute("take boat");
        ClearOutput();

        Execute("put boat in river");

        Assert.Contains("get in the boat then launch it", ConsoleOut);
        Assert.Same(player, Get<MagicBoat>().Parent);
        Assert.Same(Get<DamBase>(), Location);
    }

    [Fact]
    public void launching_from_the_reservoir_reaches_the_lake_without_a_current()
    {
        LightTheLamp();
        BoardedAt<ReservoirSouth>();

        Execute("launch boat");

        Assert.Contains("You are on the lake", ConsoleOut);
        Assert.Same(Get<Reservoir>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));

        ClearOutput();
        Execute("south");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<ReservoirSouth>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);

        ClearOutput();
        Execute("north");

        Assert.Contains("You would drown.", ConsoleOut);
        Assert.Same(Get<ReservoirSouth>(), Location);
        Assert.False(Flags.LowTide);
    }

    [Fact]
    public void launching_from_the_stream_bank_reaches_the_channel_without_a_current()
    {
        BoardedAt<StreamView>();

        Execute("launch boat");

        Assert.Contains("gently flowing stream", ConsoleOut);
        Assert.Same(Get<InStream>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
        Assert.Equal(0, Clock.Ticks(Get<River>().RiverDaemon));

        ClearOutput();
        Execute("land");

        Assert.Contains("comes to a rest on the shore", ConsoleOut);
        Assert.Same(Get<StreamView>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    [Fact]
    public void drifting_into_the_dark_keeps_you_in_the_boat()
    {
        LaunchFrom<DamBase>();
        Flags.AlwaysLit = false;
        State.Lit = true;
        ClearOutput();

        Tick(5);

        Assert.Contains("dark place", ConsoleOut);
        Assert.Contains("pitch black", ConsoleOut);
        Assert.Same(Get<River3>(), Location);
        Assert.Same(Get<MagicBoat>(), player.Parent);
    }

    private void LightTheLamp()
    {
        var lantern = Inv<BrassLantern>();
        lantern.On = true;
        lantern.Light = true;
    }

    private void AtThePile()
    {
        Location = Get<DamBase>();
        Inv<AirPump>();
    }

    private MagicBoat InflateHere()
    {
        Get<PileOfPlastic>().Move(Location);
        Inv<AirPump>();
        Execute("inflate boat with pump");

        var boat = Get<MagicBoat>();
        Assert.False(boat.Deflated);
        Assert.Same(Location, boat.Parent);
        Assert.Null(Get<PileOfPlastic>().Parent);
        ClearOutput();
        return boat;
    }

    private MagicBoat BoardedAt<T>() where T : Room
    {
        Location = Get<T>();
        var boat = InflateHere();
        Execute("board boat");
        Assert.Same(boat, player.Parent);
        ClearOutput();
        return boat;
    }

    private MagicBoat LaunchFrom<T>() where T : Room
    {
        var boat = BoardedAt<T>();
        Execute("launch boat");
        Assert.Same(boat, player.Parent);
        return boat;
    }

    private void PunctureByBoarding()
    {
        Location = Get<DamBase>();
        InflateHere();
        Inv<Sword>();
        Execute("board boat");
        Assert.Same(Get<DamBase>(), Get<PuncturedBoat>().Parent);
        ClearOutput();
    }

    private static void Tick(int times)
    {
        for (var i = 0; i < times; i++)
        {
            Clock.Run(true);
        }
    }
}
