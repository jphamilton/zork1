using Zork1.Handlers;
using Zork1.Library.Parsing;
using Zork1.Library.Things;
using Zork1.Things;

namespace Zork1.Library;

public class MainLoop
{
    private static Frame _previous;
    private static Frame _lastAction;

    public MainLoop(Story story)
    {
        AppDomain.CurrentDomain.ProcessExit += (s, e) => Output.StopScripting();

        Console.Title = story.Title;
        Output.Initialize(Console.Out, new WordWrap(80));
        Prompt.Initialize(Console.In);
        Context.Story = story ?? throw new ArgumentNullException(nameof(story));
    }

    // forget the unfinished and repeatable commands of an earlier game
    public static void Reset()
    {
        _previous = null;
        _lastAction = null;
    }

    public void Run()
    {
        Context.Story.Initialize();

        while (!Flags.Done)
        {
            try
            {
                var input = Prompt.GetInput();

                if (input == null)
                {
                    // end of piped input
                    break;
                }

                if (string.IsNullOrEmpty(input))
                {
                    Output.Print(Messages.BegYourPardon);
                    continue;
                }

                // split input into one or more commands
                var commands = CommandLine.GetCommands(input);

                State.Commands = commands.Count;

                string error = null;

                foreach (var command in commands)
                {
                    if (!CommandRun(command, out error))
                    {
                        break;
                    }

                    State.Commands--;

                    if (State.Commands <= 0)
                    {
                        break;
                    }
                }

                if (error != null)
                {
                    Output.Print(error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        if (Console.IsInputRedirected)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(true);
    }

    public static bool CommandRun(string command, out string error)
    {
        error = null;

        var room = Player.Location;

        // do we have light?
        State.Lit = Query.Light(room);
        var wasLit = State.Lit;

        var frame = Parser.Parse(command, _previous);

        if (frame.IsError || frame.Orphan)
        {
            _lastAction = null;
            error = frame.Error;
            _previous = frame;
            return false;
        }

        _previous = null;

        Frame tempFrame;

        bool isAgain = frame.Sub is Again;

        if (isAgain)
        {
            if (_lastAction != null)
            {
                tempFrame = _lastAction;
            }
            else
            {
                Output.Print(Messages.BegYourPardon);
                return false;
            }
        }
        else
        {
            tempFrame = frame;
        }

        var action = new Command(tempFrame);

        var status = action.Run();

        if (status.Success && !isAgain && frame.Sub is not Restart)
        {
            _lastAction = tempFrame;
        }

        // check if lights came on or off or if we moved into a dark room
        // (after a restore or restart there is nothing to compare with)
        if (frame.Sub is not (Restore or Restart))
        {
            CurrentRoom.CheckLight(room, wasLit);
        }

        // run daemons while Verb/Noun/Second still describe this command
        var died = status.Died;

        if (!Flags.Done && !tempFrame.Sub.NoTurn)
        {
            try
            {
                Clock.Run(false);
            }
            catch (DeathException dx)
            {
                // killed by something that happened between commands
                Command.Die(dx);
                died = true;
            }
        }

        Context.Verb = null;
        Context.Noun = null;
        Context.Second = null;

        // anything else typed on the same line is dropped after a death
        return !died && !Flags.Done;
    }
}
