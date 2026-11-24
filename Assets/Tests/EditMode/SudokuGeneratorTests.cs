using NUnit.Framework;

public class SudokuGeneratorTests
{
    private const Difficulty level = Difficulty.Easy;

    [Test]
    public void GenerateFullGrid_HasNoEmptyCells()
    {
        Board grid = SudokuGenerator.GenerateFullGrid(123);
        Assert.AreEqual(Board.CellCount, TestHelpers.CountGivens(grid));
    }

    [Test]
    public void GenerateFullGrid_IsValid()
    {
        Board grid = SudokuGenerator.GenerateFullGrid(123);
        Assert.AreEqual(1, SudokuSolver.CountSolutions(grid, 2));
    }

    [Test]
    public void GenerateFullGrid_SameSeed_SameGrid()
    {
        Board a = SudokuGenerator.GenerateFullGrid(123);
        Board b = SudokuGenerator.GenerateFullGrid(123);
        Assert.IsTrue(TestHelpers.AreSame(a, b));
    }

    [Test]
    public void GenerateFullGrid_DifferentSeeds_DifferentGrids()
    {
        Board a = SudokuGenerator.GenerateFullGrid(1);
        Board b = SudokuGenerator.GenerateFullGrid(2);
        Assert.IsFalse(TestHelpers.AreSame(a, b));
    }

    [Test]
    public void GeneratePuzzle_HasExactlyOneSolution()
    {
        for (int seed = 1; seed <= 30; seed++)
        {
            Board puzzle = SudokuGenerator.GeneratePuzzle(seed, level);
            Assert.AreEqual(1, SudokuSolver.CountSolutions(puzzle, 2),
                "Seed " + seed + " does not have exactly one solution.");
        }
    }

    [Test]
    public void GeneratePuzzle_SameSeed_SamePuzzle()
    {
        Board a = SudokuGenerator.GeneratePuzzle(123, level);
        Board b = SudokuGenerator.GeneratePuzzle(123, level);
        Assert.IsTrue(TestHelpers.AreSame(a, b));
    }

    [Test]
    public void GeneratePuzzle_HasAtLeastRequestedClues()
    {
        Board puzzle = SudokuGenerator.GeneratePuzzle(123, level);
        Assert.GreaterOrEqual(TestHelpers.CountGivens(puzzle), DifficultySettings.GetClues(level));
    }

    [Test]
    public void GeneratePuzzle_GivensMatchFullGrid()
    {
        Board puzzle = SudokuGenerator.GeneratePuzzle(123, level);
        Board full = SudokuGenerator.GenerateFullGrid(123);

        for (int i = 0; i < Board.CellCount; i++)
        {
            if (puzzle.Get(i) == 0) continue;
            Assert.AreEqual(full.Get(i), puzzle.Get(i), "Cell " + i + " differs.");
        }
    }
    [Test, Timeout(10000)]
    public void GeneratePuzzle_HardClueCount_FinishesInTime()
    {
        Board puzzle = SudokuGenerator.GeneratePuzzle(123, Difficulty.Medium);
        Assert.AreEqual(1, SudokuSolver.CountSolutions(puzzle, 2));
    }
}