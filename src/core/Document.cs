using System.Reflection.Metadata;

namespace Nitrate;

/// <summary>
/// The Document object represents a file, and it's associated data (the buffer) It's basically a meta interface
/// for the buffer object.
/// </summary>
public class Document
{
    public Buffer Buffer = new Buffer();
    public string FileName = "Untitled";
    private string _filePath = Directory.GetCurrentDirectory();
    private bool _fileLoaded = false;
    public bool Modified => Buffer.State == Buffer.BufferState.Modified;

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
            return false;
        }

        SetFileProperties(path);
        Buffer.LoadFile(_filePath);
        
        return true;
    }

    public void SetFileProperties(string path)
    {
        _filePath = Path.GetFullPath(path);
        FileName = Path.GetFileName(_filePath);
        _fileLoaded = true;
    }

    public bool SaveFile()
    {
        if (!_fileLoaded)
        {
            return false;
        }
        
        Buffer.SaveFile(_filePath);

        return true;
    }
}