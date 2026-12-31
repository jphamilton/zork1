using Zork1.Library.Parsing;

namespace Tests.Parsing;
public class CommandLineTests : BaseTestFixture
{
    [Fact]
    public void should_split_on_and_then()
    {
        var commands = CommandLine.GetCommands("open mailbox and then read leaflet");
        Assert.Equal(2, commands.Count);
        Assert.Equal("open mailbox", commands[0]);
        Assert.Equal("read leaflet", commands[1]);
    }

    [Fact]
    public void should_not_split_on_and()
    {
        var commands = CommandLine.GetCommands("take box and hat");
        Assert.Equal("take box hat", commands[0]);
    }

    [Fact]
    public void should_split_on_and()
    {
        var commands = CommandLine.GetCommands("open mailbox and take all");
        Assert.Equal("open mailbox", commands[0]);
        Assert.Equal("take all", commands[1]);
    }

    [Fact]
    public void should_split_on_period()
    {
        var commands = CommandLine.GetCommands("open mailbox.read leaflet.");
        Assert.Equal(2, commands.Count);
        Assert.Equal("open mailbox", commands[0]);
        Assert.Equal("read leaflet", commands[1]);
    }

    [Theory]
    [InlineData("n. e. u", "n|e|u")]
    [InlineData("n then e then u", "n|e|u")]
    [InlineData("look. get lamp", "look|get lamp")]
    [InlineData("open case and get sword", "open case|get sword")]
    [InlineData("take bottle and lamp", "take bottle lamp")]
    [InlineData("take bottle, lamp", "take bottle lamp")]
    [InlineData("look. xyzzyx", "look|xyzzyx")]
    [InlineData("look.", "look")]
    [InlineData("look then and east", "look|east")]
    public void shorthand_and_synonyms_start_a_new_command(string input, string expected)
    {
        Assert.Equal(expected.Split('|'), CommandLine.GetCommands(input));
    }

    [Fact]
    public void actors_1()
    {
        // tell thief "drop knife"
        var commands = CommandLine.GetCommands("tell thief \"drop knife\"");
        Assert.Equal(["tell thief \"drop knife\""], commands);
    }

    [Fact]
    public void actors_2()
    {
        // tell thief
        // drop knife
        var commands = CommandLine.GetCommands("thief, drop knife");
        Assert.Equal(["thief", "drop knife"], commands);
    }

    [Fact]
    public void actors_3()
    {
        // multi-command with talking - this syntax will run both commands
        // drop sword
        // tell troll
        // drop axe
        var commands = CommandLine.GetCommands("drop sword and tell troll \"drop axe\"");
        Assert.Equal(["drop sword", "tell troll \"drop axe\""], commands);
    }

    [Fact]
    public void actors_4()
    {
        // multi-command with talking - the original discards everything after talk (drop sword not run),
        // but talking to actors is not implemented yet
        var commands = CommandLine.GetCommands("tell troll \"drop axe\" and drop sword");
        Assert.Equal(["tell troll \"drop axe\"", "drop sword"], commands);
    }

    [Fact]
    public void actors_5()
    {
        // empty tell
        // this will reach Before<Tell> on troll
        var commands = CommandLine.GetCommands("tell troll");
        Assert.Equal(["tell troll"], commands);
    }

    [Fact]
    public void can_say_things()
    {
        // tell me
        // hello
        var commands = CommandLine.GetCommands("say \"hello\"");
        Assert.Equal(["say \"hello\""], commands);
    }
}
