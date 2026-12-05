namespace Nitrate;

using static MessageEvent;
using static SimpleModeUtils;

public static class SimpleModeEvents
{
    public static void OnDocumentMessageEvent(object? sender, MessageEventArgs e)
    {
        PrintMessage(e.Message);
    }
}