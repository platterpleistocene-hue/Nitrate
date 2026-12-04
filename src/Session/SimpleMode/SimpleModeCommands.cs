namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeUtils;

public class SimpleModeCommands
{
    public record Command(string CommandName, string CommandDescription);
    
    public static Dictionary<Command, Action> CommandMap = new()
    {
        {new Command("i", "Insert at the current cursor position"), CommandBufferInsert},
        {new Command("a", "Append a new line at the current position"), CommandBufferAppendLine},
        {new Command("d", "Delete at the current cursor position"), CommandBufferDelete},
        {new Command("da", "Delete a specified amount of characters at the current position"), CommandBufferDeleteAmount},
        {new Command("dl", "Delete the contents of the current line"), CommandBufferDeleteLine},
        {new Command("h", "Move the editing cursor by one to the left"), CommandMoveCursorLeft},
        {new Command("l", "Move the editing cursor by one to the right"), CommandMoveCursorRight},
        {new Command("k", "Move the editing cursor by one up"), CommandMoveCursorUp},
        {new Command("j", "Move the editing cursor by one down"), CommandMoveCursorDown},
        {new Command("e", "Move the editing cursor to the end of the line"), CommandMoveCursorEnd},
        {new Command("s", "Move the editing cursor to the start of the line"), CommandMoveCursorHome},
        {new Command("g", "Move the editing cursor to a specific line"), CommandMoveCursorToLine},
        {new Command("p", "Print the editing cursor's position"), CommandPrintEditorCursorPos},
        {new Command("o", "Open a file for editing"), CommandDocumentOpenFile},
        {new Command("w", "Save the opened file"), CommandDocumentSaveFile},
        {new Command("q", "Quit the program (does not save the file at this time)"), CommandQuit},
        {new Command("!", "Show info about file"), CommandDocInfo},
        {new Command("/", "List all the lines within the file"), CommandDocPrint},
        {new Command("?", "Display this help menu"), CommandHelp},
    };
    
    /* COMMANDS IMPLEMENTATION
     * Note: Commands must be in the specified order in which they are created in the command map
     */
    
    public static void CommandBufferInsert()
    {
        string insertionData = Console.ReadLine();
        Doc.Buffer.Insert(insertionData);
    }
    
    public static void CommandBufferAppendLine()
    {
        Doc.Buffer.AppendLine();
    }

    public static void CommandBufferDelete()
    {
        Doc.Buffer.Delete();
    }

    public static void CommandBufferDeleteAmount()
    {
        int amount = IntegerInput("Enter the specified amount of times to delete characters", true);
        Doc.Buffer.Delete(amount);
    }

    public static void CommandBufferDeleteLine()
    {
        Doc.Buffer.EraseLine();
        Doc.Buffer.Delete();
    }

    public static void CommandMoveCursorLeft()
    {
        Doc.Buffer.Position.Left();
    }
    
    public static void CommandMoveCursorRight()
    {
        Doc.Buffer.Position.Right();
    }
    
    public static void CommandMoveCursorUp()
    {
        Doc.Buffer.Position.Up();
    }
    
    public static void CommandMoveCursorDown()
    {
        Doc.Buffer.Position.Down();
    }

    public static void CommandMoveCursorEnd()
    {
        Doc.Buffer.Position.End();
    }
    
    public static void CommandMoveCursorHome()
    {
        Doc.Buffer.Position.Home();
    }

    public static void CommandMoveCursorToLine()
    {
        
        int lineNumber = IntegerInput("Enter line number to go to", true);
        Doc.Buffer.Position.GotoLine(lineNumber);
    }

    public static void CommandPrintEditorCursorPos()
    {
        int x = Doc.Buffer.Position.X;
        int y = Doc.Buffer.Position.Y;
        
        Console.WriteLine($"X: {x}, Y: {y}");
    }

    public static void CommandDocumentOpenFile()
    {
        Console.WriteLine("\nEnter the file name and/or path to load");
        string path = Console.ReadLine();
        
        DocumentEvent loadedFile = Doc.LoadFile(path);

        if (loadedFile == DocumentEvent.FileNotLoaded)
        {
            Console.WriteLine("Failed to load file. Path specified does not exist.\n");
            return;
        }

        Console.WriteLine($"File '{Doc.FileName}' opened for editing.\n");
    }
    
    public static void CommandDocumentSaveFile()
    {
        DocumentEvent savedFile = Doc.SaveFile();

        if (savedFile == DocumentEvent.FileNotYetSaved)
        {
            Console.WriteLine("\nFile not yet saved. Enter a file name below to save it.");
            string getPath = Console.ReadLine();
            Doc.SetFileProperties(getPath);
            savedFile = Doc.SaveFile();
        }

        // Other errors will eventually be handled
        if (savedFile == DocumentEvent.FileSaved)
        {
            Console.WriteLine($"\nFile \"{Doc.FileName}\" has been saved to disk.\n");
        }
    }

    public static void CommandQuit()
    {
        Running = false;
    }
    
    public static void CommandDocInfo()
    {
        Console.WriteLine($"\"{Doc.FileName}\"");
        Console.WriteLine($"Len: {Doc.Buffer.LineCount}");
    }

    public static void CommandDocPrint()
    {
        PrintMessage("Printing all lines within the buffer...");
        for (int i = 0; i < Doc.Buffer.LineCount; ++i)
        {
            PrintDocLine(i, false);
        }
        Console.WriteLine();
    }
    
    public static void CommandHelp()
    {
        Console.WriteLine("\nCommands list:\n");
        
        foreach (var command in CommandMap)
        {
            Console.WriteLine($"{command.Key.CommandName}");
            Console.WriteLine($"    {command.Key.CommandDescription}");
        }
        Console.WriteLine();
    }
}