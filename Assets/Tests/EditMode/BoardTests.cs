using System;
using NUnit.Framework;

public class BoardTests
{
    [TestCase(0, 0)]
    [TestCase(8, 0)]
    [TestCase(80, 8)]
    public void GetRow_ReturnsExpected(int index, int expected)
    {
        Assert.AreEqual(expected, Board.GetRow(index));
    }

    [TestCase(0, 0)]
    [TestCase(72, 0)]
    [TestCase(80, 8)]
    public void GetColumn_ReturnsExpected(int index, int expected)
    {
        Assert.AreEqual(expected, Board.GetColumn(index));
    }

    [TestCase(0, 0)]
    [TestCase(72, 6)]
    [TestCase(80, 8)]
    public void GetBox_ReturnsExpected(int index, int expected)
    {
        Assert.AreEqual(expected, Board.GetBox(index));
    }

    [Test]
    public void NewBoard_IsAllZeros()
    {
        Board board = new Board();
        for (int i = 0; i < Board.CellCount; i++)
            Assert.AreEqual(0, board.Get(i));
    }

    [Test]
    public void SetThenGet_ReturnsValue()
    {
        Board board = new Board();
        board.Set(40, 7);
        Assert.AreEqual(7, board.Get(40));
    }

    [TestCase(-1)]
    [TestCase(81)]
    public void Get_BadIndex_Throws(int index)
    {
        Board board = new Board();
        Assert.Throws<ArgumentOutOfRangeException>(() => board.Get(index));
    }

    [TestCase(-1, 5)]
    [TestCase(81, 5)]
    [TestCase(0, -1)]
    public void Set_BadInput_Throws(int index, int value)
    {
        Board board = new Board();
        Assert.Throws<ArgumentOutOfRangeException>(() => board.Set(index, value));
    }

    [Test]
    public void Clone_CopiesValues()
    {
        Board board = new Board();
        board.Set(10, 3);
        Board copy = board.Clone();
        Assert.AreEqual(3, copy.Get(10));
    }

    [Test]
    public void Clone_ChangingCopyDoesNotChangeOriginal()
    {
        Board board = new Board();
        board.Set(0, 5);
        Board copy = board.Clone();
        copy.Set(0, 7);
        Assert.AreEqual(5, board.Get(0));
        Assert.AreEqual(7, copy.Get(0));
    }
    [Test]
    public void FromString_LoadsValues()
    {
        Board board = Board.FromString(
            "530070000600195000098000060800060003400803001700020006060000280000419005000080079");

        Assert.AreEqual(5, board.Get(0));
        Assert.AreEqual(0, board.Get(2));
        Assert.AreEqual(9, board.Get(80));
    }

    [Test]
    public void FromString_WrongLength_Throws()
    {
        string tooShort = new string('0', 80);
        Assert.Throws<ArgumentException>(() => Board.FromString(tooShort));
    }
}