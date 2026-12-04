using System.Reflection.Metadata;

namespace Nitrate;

/// <summary>
/// The Document object represents a file, and it's associated data (the buffer) It's basically a meta interface
/// for the buffer object.
/// </summary>

/* TODO: Replace the method enum returns with events to make it more extensible. Currently, errors are written in
simple mode, but is limiting if we want to add more interfaces to the frontend. (i.e TUI, GUI) */
public enum DocumentEvent
{
    FileLoaded,
    FileNotLoaded,
    FileNotYetSaved,
    FileSaved,
}

public class Document
{
    public Buffer Buffer = new Buffer();
    public string FileName = "Untitled";
    private string _filePath = Directory.GetCurrentDirectory();
    private bool _fileLoaded = false;

    public Document()
    {
    }
    
    public Document(string path)
    {
        LoadFile(path);
    }

    public DocumentEvent LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            return DocumentEvent.FileNotLoaded;
        }

        SetFileProperties(path);
        Buffer.LoadFile(_filePath);
        
        return DocumentEvent.FileLoaded;
    }

    public void SetFileProperties(string path)
    {
        _filePath = Path.GetFullPath(path);
        FileName = Path.GetFileName(_filePath);
        _fileLoaded = true;
    }

    public DocumentEvent SaveFile()
    {
        if (!_fileLoaded)
        {
            return DocumentEvent.FileNotYetSaved;
        }
        
        Buffer.SaveFile(_filePath);

        return DocumentEvent.FileSaved;
    }
}