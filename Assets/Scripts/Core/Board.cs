using System;
using System.Text;

public class Board
{
    public const int Size = 9;
    public const int CellCount = 81;
    private readonly int[] cells;

    public Board()
    {
        cells = new int[CellCount];
    }

    public int Get(int index)
    {
        CheckIndex(index);
        return cells[index];
    }

    public void Set(int index, int value)
    {
        CheckIndex(index);
        if (value < 0 || value > Size)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
        cells[index] = value;
    }
    private static void CheckIndex(int index)
    {
        if (index < 0 || index >= CellCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    public static int GetRow(int index)
    {
        return index / Size;
    }
    public static int GetColumn(int index)
    {
        return index % Size;
    }
    public static int GetBox(int index)
    {
        return (GetRow(index) / 3) * 3 + GetColumn(index) / 3;
    }
    public Board Clone()
    {
        Board copy = new Board();
        for (int i = 0; i < CellCount; i++)
        {
            copy.cells[i] = cells[i];
        }
        return copy;
    }
    public static Board FromString(string text)
    {
        if (text == null || text.Length != CellCount)
            throw new ArgumentException("Need exactly 81 chars");

        Board board = new Board();
        for (int i = 0; i < CellCount; i++)
        {
            char c = text[i];
            board.Set(i, c == '.' ? 0 : c - '0');
        }
        return board;
    }
    public override string ToString()
    {
        StringBuilder text = new StringBuilder(CellCount);
        for (int i = 0; i < CellCount; i++)
        {
            text.Append(cells[i]);
        }
        return text.ToString();
    }
}
