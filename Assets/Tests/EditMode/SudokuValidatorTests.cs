using System;
using NUnit.Framework;

public class SudokuValidatorTests
{
    private static Board BoardWith(int index, int digit)
    {
        Board board = new Board();
        board.Set(index, digit);
        return board;
    }

    [Test]
    public void CanPlace_SameRow_ReturnsFalse()
    {
        Assert.IsFalse(SudokuValidator.CanPlace(BoardWith(0, 5), 1, 5));
    }

    [Test]
    public void CanPlace_SameColumn_ReturnsFalse()
    {
        Assert.IsFalse(SudokuValidator.CanPlace(BoardWith(0, 5), 9, 5));
    }

    [Test]
    public void CanPlace_SameBox_ReturnsFalse()
    {
        Assert.IsFalse(SudokuValidator.CanPlace(BoardWith(0, 5), 10, 5));
    }

    [Test]
    public void CanPlace_OppositeCornerOfSameBox_ReturnsFalse()
    {
        // cell 20 is row 2, column 2: shares only the box with cell 0
        Assert.IsFalse(SudokuValidator.CanPlace(BoardWith(0, 5), 20, 5));
    }

    [Test]
    public void CanPlace_UnrelatedCell_ReturnsTrue()
    {
        Assert.IsTrue(SudokuValidator.CanPlace(BoardWith(0, 5), 40, 5));
    }

    [Test]
    public void CanPlace_NextBoxOver_ReturnsTrue()
    {
        // cell 30 is row 3, column 3: no shared row, column or box
        Assert.IsTrue(SudokuValidator.CanPlace(BoardWith(0, 5), 30, 5));
    }

    [Test]
    public void CanPlace_DifferentDigit_ReturnsTrue()
    {
        Assert.IsTrue(SudokuValidator.CanPlace(BoardWith(0, 5), 1, 6));
    }

    [Test]
    public void CanPlace_DigitZero_AlwaysTrue()
    {
        Assert.IsTrue(SudokuValidator.CanPlace(BoardWith(0, 5), 1, 0));
    }

    [Test]
    public void CanPlace_CellDoesNotClashWithItself()
    {
        Assert.IsTrue(SudokuValidator.CanPlace(BoardWith(0, 5), 0, 5));
    }

    [Test]
    public void CanPlace_ExactlyTwentyCellsRefuseTheDigit()
    {
        Board board = BoardWith(40, 5);
        int refused = 0;
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (i == 40) continue;
            if (!SudokuValidator.CanPlace(board, i, 5)) refused++;
        }
        Assert.AreEqual(20, refused);
    }
}