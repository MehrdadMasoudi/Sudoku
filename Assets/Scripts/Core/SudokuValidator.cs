using System.Collections.Generic;

public class SudokuValidator
{
    private static readonly int[][] Peers = new int[Board.CellCount][];
    static SudokuValidator()
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            List<int> list = new List<int>();
            for (int j = 0; j < Board.CellCount; j++)
            {
                if (j == i) continue;
                if (Board.GetRow(j) == Board.GetRow(i) || Board.GetColumn(j) == Board.GetColumn(i) || Board.GetBox(j) == Board.GetBox(i))
                {
                    list.Add(j);
                }
            }
            Peers[i] = list.ToArray();
        }
    }
    public static bool CanPlace(Board board, int index, int digit)
    {
        if (digit == 0) return true;
        foreach (int peer in Peers[index])
        {
            if (board.Get(peer) == digit) return false;
        }
        return true;
    }
    public static int[] GetPeers(int index)
    {
        return Peers[index];
    }
    public static bool CanPlaceIgnoringSelf(Board board, int index, int value)
    {
        foreach (int peer in GetPeers(index))
            if (board.Get(peer) == value) return false;
        return true;
    }
}
