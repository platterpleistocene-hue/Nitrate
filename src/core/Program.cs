namespace Nitrate;

public static class State
{
    public const string Version = "Nitrate Text Editor v0.0 - codename Aleph";
}

class Program
{
    static void Main(string[] args)
    {
        SimpleModeSession.StartSession(args);
        SimpleModeSession.MainLoop();
    }
}