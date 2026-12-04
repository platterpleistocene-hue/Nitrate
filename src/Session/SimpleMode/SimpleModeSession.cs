namespace Nitrate;

/// <summary>
/// Interactive mode is an ed-like interface that uses a simple command line setup and user input for text editing
/// </summary>

// TODO: Make the session a regular class object so it can be used in other simplemode files

public static class SimpleModeSession
{
    private static Document _doc;
    private static bool _running = true;
    private static int bytesWritten = 0;

    // Command definitions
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
        {new Command("h", "Move the editing cursor to the start of the line"), CommandMoveCursorHome},
        {new Command("g", "Move the editing cursor to a specific line"), CommandMoveCursorToLine},
        {new Command("p", "Print the editing cursor's position"), CommandPrintEditorCursorPos},
        {new Command("o", "Open a file for editing"), CommandDocumentOpenFile},
        {new Command("s", "Save the opened file"), CommandDocumentSaveFile},
        {new Command("q", "Quit the program (does not save the file at this time)"), CommandQuit},
        {new Command("!", "Show info about the text editor"), CommandMetaInfo},
        {new Command("?", "Move the editing cursor by 1 to the left"), CommandHelp},
    };
    
    public static void StartSession(string[] args)
    {
        // Assume the last argument provided is the file provided to edit. If no file is provided, then 
        string file = "";
        
        if (args.Length > 0)
            file = args.Last();  
        
        _doc = file.Length > 0 ? new Document() : new Document(file);
        
        Console.WriteLine($"{State.Version} (simple mode)");
        Console.WriteLine("Welcome!");
        Console.WriteLine("\nNOTICE: You are currently running a very early alpha build of the program. Many essential" +
                          " functions you may expect may be incomplete or buggy. Use at your own discretion");
        Console.WriteLine("NOTICE: Currently running in simple mode. A full user interface will be added in future builds.\n");
    }
    
    /// <summary>
    ///  TODO: more modes will be added in the future, right now only input processign
    /// </summary>
    public static void MainLoop()
    {
        while (_running)
        {
            QueryCommandInput();
        }
    }

    private static void PrintCurrentLine()
    {
        int x = _doc.Buffer.Position.X;
        int y = _doc.Buffer.Position.Y;
        
        string line = _doc.Buffer.GetLine(y);
        int lineNumber = _doc.Buffer.GetLineNumber();
        
        Console.Write($" {lineNumber}|");
        
        for (int i = 0; i < line.Length; ++i) 
        {
            // Show a faux cursor
            if (i == x)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            Console.Write(line[i]);
            
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Main user interaction interface
    /// </summary>
    public static void QueryCommandInput()
    {
        PrintCurrentLine();
        Console.Write("> ");
        string? input = Console.ReadLine().ToLower();

        if (input == "") return;

        try
        {
            CommandMap.FirstOrDefault(x => x.Key.CommandName == input).Value();
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("\nInvalid command. Try again\n");
        }
    }

    private static int IntegerInput(string prompt, bool tryOnce)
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
                Console.WriteLine("Invalid integer. Aborting operation.\n");
                return 0;
            }
            Console.WriteLine("Invalid integer.\n");
        }

        return integer;
    }

    /* COMMANDS IMPLEMENTATION
     * Note: Commands must be in the specified order in which they are created in the command map
     */
    
    public static void CommandBufferInsert()
    {
        string insertionData = Console.ReadLine();
        _doc.Buffer.Insert(insertionData);
    }
    
    public static void CommandBufferAppendLine()
    {
        _doc.Buffer.AppendLine();
    }

    public static void CommandBufferDelete()
    {
        _doc.Buffer.Delete();
    }

    public static void CommandBufferDeleteAmount()
    {
        int amount = IntegerInput("Enter the specified amount of times to delete characters", true);
        _doc.Buffer.Delete(amount);
    }

    public static void CommandBufferDeleteLine()
    {
        _doc.Buffer.EraseLine();
        _doc.Buffer.Delete();
    }

    public static void CommandMoveCursorLeft()
    {
        _doc.Buffer.Position.Left();
    }
    
    public static void CommandMoveCursorRight()
    {
        _doc.Buffer.Position.Right();
    }
    
    public static void CommandMoveCursorUp()
    {
        _doc.Buffer.Position.Up();
    }
    
    public static void CommandMoveCursorDown()
    {
        _doc.Buffer.Position.Down();
    }

    public static void CommandMoveCursorEnd()
    {
        _doc.Buffer.Position.End();
    }
    
    public static void CommandMoveCursorHome()
    {
        _doc.Buffer.Position.Home();
    }

    public static void CommandMoveCursorToLine()
    {
        
        int lineNumber = IntegerInput("Enter line number to go to", true);
        _doc.Buffer.Position.GotoLine(lineNumber);
    }

    public static void CommandPrintEditorCursorPos()
    {
        int x = _doc.Buffer.Position.X;
        int y = _doc.Buffer.Position.Y;
        
        Console.WriteLine($"X: {x}, Y: {y}");
    }

    public static void CommandDocumentOpenFile()
    {
        Console.WriteLine("\nEnter the file name and/or path to load");
        string path = Console.ReadLine();
        
        DocumentEvent loadedFile = _doc.LoadFile(path);

        if (loadedFile == DocumentEvent.FileNotLoaded)
        {
            Console.WriteLine("Failed to load file. Path specified does not exist.\n");
            return;
        }

        Console.WriteLine($"File '{_doc.FileName}' opened for editing.\n");
    }
    
    public static void CommandDocumentSaveFile()
    {
        DocumentEvent savedFile = _doc.SaveFile();

        if (savedFile == DocumentEvent.FileNotYetSaved)
        {
            Console.WriteLine("\nFile not yet saved. Enter a file name below to save it.");
            string getPath = Console.ReadLine();
            _doc.SetFileProperties(getPath);
            savedFile = _doc.SaveFile();
        }

        // Other errors will eventually be handled
        if (savedFile == DocumentEvent.FileSaved)
        {
            Console.WriteLine($"\nFile \"{_doc.FileName}\" has been saved to disk.\n");
        }
    }

    public static void CommandQuit()
    {
        _running = false;
    }
    
    public static void CommandMetaInfo()
    {
        Console.WriteLine($"\n{State.Version}");
        Console.WriteLine("Written by Platter - 2026");
        Console.WriteLine("Written using C#\n");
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