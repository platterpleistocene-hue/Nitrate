namespace Nitrate;

// Archived for now
// public class MessageEvent
// {
//     public event EventHandler<MessageEventArgs>? Handler;
//     private MessageEventArgs _args = new();
//     
//     public enum MessageType
//     {
//         None,
//         Message,
//         Error,
//     }
//     
//     public enum EventType
//     {
//         FileNotFound,
//         FileSaved,
//         FileNotYetSaved,
//         FileOverwriteAttempt,
//     }
//     
//     /// <summary>
//     /// Prewritten messages for generic events
//     /// </summary>
//     private readonly Dictionary<EventType, string> _eventMessage = new()
//     {
//         { EventType.FileNotFound, "Specified file does not exist." },
//         { EventType.FileSaved, "File has been written to disk." },
//         { EventType.FileNotYetSaved, "File hasn't yet been saved." },
//         { EventType.FileOverwriteAttempt, "File with the specified name already exists." },
//     };
//     
//     public void InvokeMessage(object? sender, MessageType mType, EventType eType, string message = "")
//     {
//         string msgPrefix = mType switch
//         {
//             MessageType.None => "",
//             MessageType.Message => "MSG: ",
//             MessageType.Error => "ERR: ",
//             _ => throw new ArgumentOutOfRangeException()
//         };
//
//         // Allow for custom messages
//         if (message != "")
//             _args.Message = msgPrefix + message;
//         else
//             _args.Message = msgPrefix + _eventMessage[eType];
//
//         _args.EventType = eType;
//
//         Handler.Invoke(this, _args);
//     }
//     
//     public class MessageEventArgs : EventArgs
//     {
//         public EventType EventType;
//         public string? Message;
//     }
// }
