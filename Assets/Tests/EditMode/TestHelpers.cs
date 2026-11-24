public static class TestHelpers
{
    public static int CountGivens(Board board)
    {
        int count = 0;
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (board.Get(i) != 0) count++;
        }
        return count;
    }

    public static bool AreSame(Board a, Board b)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (a.Get(i) != b.Get(i)) return false;
        }
        return true;
    }
}