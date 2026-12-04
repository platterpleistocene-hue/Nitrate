namespace Nitrate;

public class NitrateBufferOperationException : Exception
{
    public NitrateBufferOperationException(string whatHappened)
        : base(whatHappened)
    {
    }
}