public static class SudokuSolver
{
    // the basis of what is based on a clone of the board so first it checks
    // if it is possible and valid then count the solution
    public static int CountSolutions(Board board, int limit)
    {
        Board work = board.Clone();

        if (!GivensAreValid(work)) return 0;

        return Count(work, limit);
    }

    private static int Count(Board board, int limit)
    {
        // find the empty cell with the fewest allowed digits
        int cell = -1;
        int fewest = 10;

        for (int i = 0; i < Board.CellCount; i++)
        {
            if (board.Get(i) != 0) continue;

            int options = 0;
            for (int digit = 1; digit <= Board.Size; digit++)
            {
                if (SudokuValidator.CanPlace(board, i, digit)) options++;
            }

            if (options == 0) return 0;

            if (options < fewest)
            {
                fewest = options;
                cell = i;
                if (options == 1) break;
            }
        }

        if (cell == -1) return 1;

        int total = 0;
        for (int digit = 1; digit <= Board.Size; digit++)
        {
            if (!SudokuValidator.CanPlace(board, cell, digit)) continue;

            board.Set(cell, digit);
            total += Count(board, limit);
            board.Set(cell, 0);

            if (total >= limit) return total;
        }
        return total;
    }
    private static bool GivensAreValid(Board board)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            int value = board.Get(i);
            if (value == 0) continue;

            board.Set(i, 0);
            bool ok = SudokuValidator.CanPlace(board, i, value);
            board.Set(i, value);
            if (!ok) return false;
        }
        return true;
    }
}