using System;

public static class SudokuGenerator
{
    public static Board GenerateFullGrid(int seed)
    {
        Random random = new Random(seed);
        Board board = new Board();
        Fill(board, random);
        return board;
    }

    // A puzzle with a unique solution, aiming for clues (which are the numbers count that players see) given digits.
    public static Board GeneratePuzzle(int seed, Difficulty difficulty)
    {
        int clues = DifficultySettings.GetClues(difficulty);
        Random random = new Random(seed);
        Board board = new Board();
        Fill(board, random);
        RemoveNumbers(board, clues, random);
        return board;
    }

    // Backtracking like the solver, but digits are tried in shuffled order
    // and it stops at the FIRST full grid it finds.
    private static bool Fill(Board board, Random random)
    {
        int cell = FindEmptyCell(board);
        if (cell == -1) return true;

        int[] digits = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Shuffle(digits, random);// fresh order for every cell

        foreach (int digit in digits)
        {
            if (!SudokuValidator.CanPlace(board, cell, digit)) continue;

            board.Set(cell, digit);
            if (Fill(board, random)) return true;
            board.Set(cell, 0);
        }
        return false;
    }

    private static void RemoveNumbers(Board board, int clues, Random random)
    {
        int[] order = new int[Board.CellCount];
        for (int i = 0; i < order.Length; i++) order[i] = i;
        Shuffle(order, random);                      // random removal order

        int filled = Board.CellCount;
        foreach (int cell in order)
        {
            if (filled <= clues) break;

            int saved = board.Get(cell);
            board.Set(cell, 0);

            if (SudokuSolver.CountSolutions(board, 2) == 1)
                filled--;                            // still unique: keep it removed
            else
                board.Set(cell, saved);              // not unique: put it back
        }
    }

    private static void Shuffle(int[] array, Random random)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    private static int FindEmptyCell(Board board)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (board.Get(i) == 0) return i;
        }
        return -1;
    }
}