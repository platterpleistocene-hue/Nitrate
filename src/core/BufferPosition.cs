namespace Nitrate;

/// <summary>
/// This class defines the cursor (editing) position within a text buffer.
/// </summary>
public class BufferPosition
{
    private Buffer _buffer;
    public int X;
    public int Y;

    public BufferPosition(Buffer buffer, int x, int y)
    {
        _buffer = buffer;
        X = x;
        Y = y;
    }
    
    /// <summary>
    /// Snap the cursor to the end of a line if the cursor is greater than the length of the line.
    /// </summary>
    private void ClampX()
    {
        X = Math.Min(X, _buffer.GetLine(Y).Length);
    }

    // TODO: Wrap to end of previous line if applicable
    public void Left(int amount = 1)
    {
        while (amount > 0 && !IsAtStartOfBuffer())
        {
            int changedX = X - 1;
            bool reachedStartOfLine = false;

            if (changedX < 0)
            {
                reachedStartOfLine = true;
                
                Up();
                End();
            }

            if (!reachedStartOfLine)
                X -= 1;

            --amount;
        }
    }

    public void Right(int amount = 1)
    {
        // Continue going right as long as we're not at the end of the buffer
        while (amount > 0 && !IsAtEndOfBuffer())
        {
            int changedX = X + 1;
            bool reachedEndOfLine = false;
            
            // Move to the next line if the cursor is at the end of the line
            if (changedX > _buffer.GetLine(Y).Length)
            {
                reachedEndOfLine = true;
                
                Down();
                Home();
            }

            if (!reachedEndOfLine)
                X += 1;
            
            --amount;
        }
    }

    public void Up(int amount = 1)
    {
        int changedY = Y - amount;

        if (changedY < 0)
        {
            amount = 0;
            Home();  // Jump to start of line
        }
        
        Y -= amount;
        
        ClampX();
    }

    public void Down(int amount = 1)
    {
        int changedY = Y + amount;

        if (changedY > _buffer.LineCount - 1)
        {
            Y = _buffer.LineCount - 1;
            End();  // Jump to end of the last line
        }
        else
            Y += amount;

        ClampX();
    }

    public void Home()
    {
        X = 0;
    }

    public void End()
    {
        X = _buffer.GetLine(Y).Length;
    }

    /// <summary>
    /// Jump to a specific line within the buffer
    /// </summary>
    /// <param name="lineNumber">A one-based index representing a line within the buffer</param>
    public void GotoLine(int lineNumber)
    {
        if (lineNumber < 1)
            lineNumber = 1;
        else if (lineNumber > _buffer.LineCount);
            lineNumber = _buffer.LineCount;
            
        Y = lineNumber - 1;
        ClampX();
    }

    public void GotoFileStart()
    {
        Y = 0;
    }

    public void GotoFileEnd()
    {
        Y = _buffer.LineCount;
    }

    public bool IsAtStartOfBuffer()
    {
        return X <= 0 && Y <= 0;
    }
    
    public bool IsAtEndOfBuffer()
    {
        return X >= _buffer.GetLine(Y).Length && Y >= _buffer.LineCount - 1;
    }
}
