using System.Reflection.Metadata;

namespace Nitrate;

using static MessageEvent;

/// <summary>
/// The Document object represents a file, and it's associated data (the buffer) It's basically a meta interface
/// for the buffer object.
/// </summary>

/* TODO: Replace the method enum returns with events to make it more extensible. Currently, errors are written in
simple mode, but is limiting if we want to add more interfaces to the frontend. (i.e TUI, GUI) */

public class Document
{
    public Buffer Buffer = new Buffer();
    public string FileName = "Untitled";
    private string _filePath = Directory.GetCurrentDirectory();
    private bool _fileLoaded = false;
    public MessageEvent MessageEvent = new();

    public Document()
    {
    }
    
    public Document(string path)
    {
        LoadFile(path);
    }

    public bool LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            MessageEvent.InvokeMessage(this, MessageType.Error, EventType.FileNotFound);
            return false;
        }

        SetFileProperties(path);
        Buffer.LoadFile(_filePath);
        
        return true;
    }

    private void SetFileProperties(string path)
    {
        _filePath = Path.GetFullPath(path);
        FileName = Path.GetFileName(_filePath);
        _fileLoaded = true;
    }

    public void SaveFile()
    {
        if (!_fileLoaded)
        {
            MessageEvent.InvokeMessage(this, MessageType.Message, EventType.FileNotYetSaved);
            return;
        }
        
        Buffer.SaveFile(_filePath);

        MessageEvent.InvokeMessage(this, MessageType.Message, EventType.FileSaved);
    }
}