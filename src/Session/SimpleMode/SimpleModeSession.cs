namespace Nitrate;

using static SimpleModeUtils;
using static SimpleModeEvents;
using static MessageEvent;

/// <summary>
/// Simple/interactive mode is an ed-like interface that uses a simple command line setup and user input for text editing
/// </summary>
public static class SimpleModeSession
{
    public static Document Doc;
    public static bool Running = true;
    public static EventHandler SessionEventHandler;

    public static void StartSession(string[] args)
    {
        // Assume the last argument provided is the file provided to edit. If no file is provided, then 
        string file = "";
        
        if (args.Length > 0)
            file = args.Last();  
        
        Doc = file.Length > 0 ? new Document() : new Document(file);
        
        Console.WriteLine($"{State.Version} (simple mode)");
        Console.WriteLine("Welcome!");
        Console.WriteLine("\nNOTICE: You are currently running a very early alpha build of the program. Many essential" +
                          " functions you may expect may be incomplete or buggy. Use at your own discretion");
        Console.WriteLine("NOTICE: Currently running in simple mode. A full user interface will be added in future builds.\n");

        Doc.MessageEvent.Handler += OnDocumentMessageEvent;
    }

    
    /// <summary>
    ///  TODO: more modes will be added in the future, right now only input processign
    /// </summary>
    public static void MainLoop()
    {
        while (Running)
        {
            QueryCommandInput();
        }
    }
}