using Zork1.Library;
using Zork1.Rooms;
using Zork1.Things;

namespace Tests.Scenarios;

public class TrophyCaseTests : BaseTestFixture
{
    private readonly TrophyCase _case;
    private readonly Object _painting;

    public TrophyCaseTests()
    {
        Location = Get<LivingRoom>();
        _case = Get<TrophyCase>();
        _case.Open = true;
        _painting = Inv<Painting>();
        _painting.TakeValue = 0;
    }

    [Fact]
    public void a_closed_case_scores_nothing_however_often_you_try()
    {
        _case.Open = false;

        Execute("put painting in case");
        Execute("put painting in case");

        Assert.Same(player, _painting.Parent);
        Assert.Equal(0, State.Score);
    }

    [Fact]
    public void an_open_case_scores_a_treasure_once()
    {
        Execute("put painting in case");

        Assert.Same(_case, _painting.Parent);
        Assert.Equal(_painting.TrophyValue, State.Score);

        Execute("put painting in case");
        Assert.Equal(_painting.TrophyValue, State.Score);
    }

    [Fact]
    public void taking_a_treasure_out_and_putting_it_back_changes_nothing()
    {
        Execute("put painting in case");
        Execute("take painting");

        Assert.Same(player, _painting.Parent);
        Assert.Equal(0, State.Score);

        Execute("put painting in case");
        Assert.Equal(_painting.TrophyValue, State.Score);
    }

    [Fact]
    public void a_take_that_fails_keeps_the_points()
    {
        Execute("put painting in case");
        State.LoadMax = 0;

        Execute("take painting");

        Assert.Same(_case, _painting.Parent);
        Assert.Equal(_painting.TrophyValue, State.Score);
    }

    [Fact]
    public void something_worthless_scores_nothing()
    {
        Inv<Sword>();

        Execute("put sword in case");

        Assert.Same(_case, Get<Sword>().Parent);
        Assert.Equal(0, State.Score);
    }

    [Fact]
    public void the_last_treasure_reveals_the_map_once()
    {
        State.Score = 350 - _painting.TrophyValue;
        Get<WestOfHouse>().Visited = true;

        Execute("put painting in case");

        Assert.Equal(350, State.Score);
        Assert.True(Flags.Won);
        Assert.False(Get<AncientMap>().Concealed);
        Assert.False(Get<WestOfHouse>().Visited);
        Assert.Contains("An almost inaudible voice", ConsoleOut);

        ClearOutput();
        Execute("take painting");
        Execute("put painting in case");
        Assert.DoesNotContain("inaudible", ConsoleOut);
    }
}
