using NUnit.Framework;

public class SudokuSolverTests
{
    private const string KnownPuzzle =
        "530070000600195000098000060800060003400803001700020006060000280000419005000080079";

    private const string SolvedGrid =
        "534678912672195348198342567859761423426853791713924856961537284287419635345286179";

    [Test]
    public void CountSolutions_KnownPuzzle_ReturnsOne()
    {
        Board board = Board.FromString(KnownPuzzle);
        Assert.AreEqual(1, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_EmptyBoard_ReturnsTwo()
    {
        Assert.AreEqual(2, SudokuSolver.CountSolutions(new Board(), 2));
    }

    [Test]
    public void CountSolutions_EmptyBoardLimitOne_ReturnsOne()
    {
        Assert.AreEqual(1, SudokuSolver.CountSolutions(new Board(), 1));
    }

    [Test]
    public void CountSolutions_DuplicateInRow_ReturnsZero()
    {
        Board board = new Board();
        board.Set(0, 5);
        board.Set(1, 5);   // same row as cell 0
        Assert.AreEqual(0, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_DuplicateInColumn_ReturnsZero()
    {
        Board board = new Board();
        board.Set(0, 5);
        board.Set(9, 5);   // same column as cell 0
        Assert.AreEqual(0, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_DuplicateInBox_ReturnsZero()
    {
        Board board = new Board();
        board.Set(0, 5);
        board.Set(10, 5);  // same box, different row and column
        Assert.AreEqual(0, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_FullValidGrid_ReturnsOne()
    {
        Board board = Board.FromString(SolvedGrid);
        Assert.AreEqual(1, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_OneEmptyCell_ReturnsOne()
    {
        Board board = Board.FromString(SolvedGrid);
        board.Set(40, 0);
        Assert.AreEqual(1, SudokuSolver.CountSolutions(board, 2));
    }

    [Test]
    public void CountSolutions_DoesNotChangeInputBoard()
    {
        Board board = Board.FromString(KnownPuzzle);
        Board before = board.Clone();

        SudokuSolver.CountSolutions(board, 2);

        Assert.IsTrue(TestHelpers.AreSame(before, board));
    }
}
