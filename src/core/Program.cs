namespace Nitrate;

public static class State
{
    public const string Version = "Nitrate Text Editor v0.1 - codename Aleph";
}

class Program
{
    static void Main(string[] args)
    {
        SimpleModeSession.StartSession(args);
        SimpleModeSession.MainLoop();
    }
}