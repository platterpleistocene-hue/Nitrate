using Microsoft.VisualBasic.CompilerServices;

namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeCommands;

public class SimpleModeUtils
{
    public static void PrintDocLine(int y, bool showCursor = true)
    {
        string line = Doc.Buffer.GetLine(y);
        
        Console.Write($" {y + 1}|");
        
        for (int i = 0; i < line.Length; ++i) 
        {
            // Show a faux cursor
            if (i == Doc.Buffer.Position.X && showCursor)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            Console.Write(line[i]);
            
            Console.ResetColor();
        }
        Console.WriteLine();
    }
    
    public static void QueryCommandInput()
    {
        PrintDocLine(Doc.Buffer.Position.Y);
        Console.Write("> ");
        string? input = Console.ReadLine().ToLower();

        if (input == "") return;

        try
        {
            CommandMap.FirstOrDefault(x => x.Key.CommandName == input).Value();
        }
        catch (NullReferenceException)
        {
            PrintMessage("Invalid command. Try again");
        }
    }

    /// <summary>
    /// Used for displaying notice/error messages to the user
    /// </summary>
    /// <param name="message"></param>
    public static void PrintMessage(string message)
    {
        Console.WriteLine($"\n*** {message} ***\n");
    }

    public static int IntegerInput(string prompt, bool tryOnce)
    {
        bool inputSucceeded = false;
        int integer = 0;

        while (!inputSucceeded)
        {
            Console.WriteLine($"\n{prompt}");
            Console.Write($"(int) ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out integer))
            {
                inputSucceeded = true;
                continue;
            }

            if (tryOnce)
            {
                PrintMessage("Invalid integer. Aborting operation.");
                return 0;
            }
            PrintMessage("Invalid integer.");
        }

        return integer;
    }
}