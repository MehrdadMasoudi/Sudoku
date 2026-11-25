using System;
using NUnit.Framework;

public class GameSessionTests
{
    private const int Seed = 123;
    private static readonly Board Solution = SudokuGenerator.GenerateFullGrid(Seed);

    private static GameSession NewClassic()
    {
        return new GameSession(Seed, Difficulty.Easy, GameMode.Classic);
    }

    private static GameSession NewStrict()
    {
        return new GameSession(Seed, Difficulty.Easy, GameMode.Strict);
    }

    private static int Correct(int index)
    {
        return Solution.Get(index);
    }

    private static int Wrong(int index)
    {
        return Correct(index) % Board.Size + 1;
    }

    private static int FindEmpty(GameSession s)
    {
        for (int i = 0; i < Board.CellCount; i++)
            if (s.Get(i) == 0) return i;
        return -1;
    }

    private static int FindGiven(GameSession s)
    {
        for (int i = 0; i < Board.CellCount; i++)
            if (s.IsGiven(i)) return i;
        return -1;
    }

    private static int FindEmptyPeer(GameSession s, int cell)
    {
        foreach (int peer in SudokuValidator.GetPeers(cell))
            if (s.Get(peer) == 0) return peer;
        return -1;
    }

    private static void FillWithSolution(GameSession s)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (s.IsGiven(i)) continue;
            s.Select(i);
            s.Place(Correct(i));
        }
    }

    [Test]
    public void NewGame_GivensMatchTheSolution()
    {
        GameSession s = NewClassic();

        for (int i = 0; i < Board.CellCount; i++)
            if (s.IsGiven(i)) Assert.AreEqual(Correct(i), s.Get(i));
    }

    [TestCase(-1)]
    [TestCase(81)]
    public void Select_BadIndex_Throws(int index)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewClassic().Select(index));
    }

    [Test]
    public void Place_OnEmptyCell_SetsValue()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);

        Assert.IsTrue(s.Place(Correct(cell)));
        Assert.AreEqual(Correct(cell), s.Get(cell));
    }

    [Test]
    public void Place_OnGivenCell_ReturnsFalseAndKeepsValue()
    {
        GameSession s = NewClassic();
        int given = FindGiven(s);
        s.Select(given);

        Assert.IsFalse(s.Place(Wrong(given)));
        Assert.AreEqual(Correct(given), s.Get(given));
    }

    [Test]
    public void Place_WithNothingSelected_ReturnsFalse()
    {
        Assert.IsFalse(NewClassic().Place(5));
    }

    [TestCase(0)]
    [TestCase(10)]
    public void Place_InvalidDigit_ReturnsFalse(int digit)
    {
        GameSession s = NewClassic();
        s.Select(FindEmpty(s));

        Assert.IsFalse(s.Place(digit));
    }

    [Test]
    public void Place_WrongDigit_StillPlacesWithoutMistake()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);

        Assert.IsTrue(s.Place(Wrong(cell)));
        Assert.AreEqual(0, s.Mistakes);
    }

    [Test]
    public void Erase_ClearsPlayerEntry()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Correct(cell));

        Assert.IsTrue(s.Erase());
        Assert.AreEqual(0, s.Get(cell));
    }

    [Test]
    public void Erase_OnGivenCell_KeepsValue()
    {
        GameSession s = NewClassic();
        int given = FindGiven(s);
        s.Select(given);

        Assert.IsFalse(s.Erase());
        Assert.AreEqual(Correct(given), s.Get(given));
    }

    [Test]
    public void Undo_RestoresPreviousValue()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Wrong(cell));
        s.Place(Correct(cell));

        s.Undo();

        Assert.AreEqual(Wrong(cell), s.Get(cell));
    }

    [Test]
    public void Undo_WithEmptyHistory_DoesNothing()
    {
        GameSession s = NewClassic();

        Assert.IsFalse(s.CanUndo);
        Assert.DoesNotThrow(() => s.Undo());
    }

    [Test]
    public void ToggleNote_AddsThenRemovesNote()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);

        s.ToggleNote(5);
        Assert.IsTrue(s.HasNote(cell, 5));

        s.ToggleNote(5);
        Assert.IsFalse(s.HasNote(cell, 5));
    }

    [Test]
    public void ToggleNote_OnFilledCell_ReturnsFalse()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Correct(cell));

        Assert.IsFalse(s.ToggleNote(3));
    }

    [Test]
    public void ToggleNote_ThenUndo_RemovesTheNote()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.ToggleNote(5);

        s.Undo();

        Assert.IsFalse(s.HasNote(cell, 5));
    }

    [Test]
    public void Place_ClearsThatDigitFromPeerNotesOnly()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        int peer = FindEmptyPeer(s, cell);
        int digit = Correct(cell);
        int other = Wrong(cell);
        s.Select(peer);
        s.ToggleNote(digit);
        s.ToggleNote(other);

        s.Select(cell);
        s.Place(digit);

        Assert.IsFalse(s.HasNote(peer, digit));
        Assert.IsTrue(s.HasNote(peer, other));
    }

    [Test]
    public void Undo_RestoresNotesClearedByPlace()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        int peer = FindEmptyPeer(s, cell);
        int digit = Correct(cell);
        s.Select(peer);
        s.ToggleNote(digit);
        s.Select(cell);
        s.Place(digit);

        s.Undo();

        Assert.IsTrue(s.HasNote(peer, digit));
    }

    [Test]
    public void HasConflict_DigitAlreadyInAPeer_ReturnsTrue()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        int filledPeer = Array.Find(SudokuValidator.GetPeers(cell), p => s.Get(p) != 0);
        s.Select(cell);
        s.Place(s.Get(filledPeer));

        Assert.IsTrue(s.HasConflict(cell));
    }

    [Test]
    public void HasConflict_CorrectDigit_ReturnsFalse()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Correct(cell));

        Assert.IsFalse(s.HasConflict(cell));
    }

    [Test]
    public void GetWrongCells_ListsOnlyIncorrectEntries()
    {
        GameSession s = NewClassic();
        int good = FindEmpty(s);
        s.Select(good);
        s.Place(Correct(good));
        int bad = FindEmptyPeer(s, good);
        s.Select(bad);
        s.Place(Wrong(bad));

        var wrong = s.GetWrongCells();

        Assert.AreEqual(1, wrong.Count);
        Assert.AreEqual(bad, wrong[0]);
    }

    [Test]
    public void FillingTheSolution_WinsOnce()
    {
        GameSession s = NewClassic();
        int won = 0;
        s.Won += () => won++;

        FillWithSolution(s);

        Assert.IsTrue(s.IsWon);
        Assert.AreEqual(1, won);
    }

    [Test]
    public void FullBoardWithWrongDigits_IsNotWon()
    {
        GameSession s = NewClassic();
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (s.IsGiven(i)) continue;
            s.Select(i);
            s.Place(Wrong(i));
        }

        Assert.IsTrue(s.IsFull());
        Assert.IsFalse(s.IsWon);
    }

    [Test]
    public void UseHint_FillsCorrectDigitAndCountsIt()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);

        int target = s.UseHint();

        Assert.AreEqual(cell, target);
        Assert.AreEqual(Correct(cell), s.Get(cell));
        Assert.AreEqual(1, s.HintsUsed);
    }

    [Test]
    public void UseHint_OnWrongSelectedCell_ReplacesTheDigit()
    {
        GameSession s = NewClassic();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Wrong(cell));

        s.UseHint();

        Assert.AreEqual(Correct(cell), s.Get(cell));
    }

    [Test]
    public void Tick_AddsTime_UnlessPaused()
    {
        GameSession s = NewClassic();

        s.Tick(2f);
        s.Pause();
        s.Tick(5f);

        Assert.AreEqual(2f, s.ElapsedSeconds, 0.001f);
    }

    [Test]
    public void Strict_WrongDigit_IsRefusedAndCounted()
    {
        GameSession s = NewStrict();
        int cell = FindEmpty(s);
        s.Select(cell);

        Assert.IsFalse(s.Place(Wrong(cell)));
        Assert.AreEqual(0, s.Get(cell));
        Assert.AreEqual(1, s.Mistakes);
    }

    [Test]
    public void Strict_ThreeMistakes_LosesOnce()
    {
        GameSession s = NewStrict();
        int lost = 0;
        s.Lost += () => lost++;
        int cell = FindEmpty(s);
        s.Select(cell);

        for (int i = 0; i < 5; i++) s.Place(Wrong(cell));

        Assert.IsTrue(s.IsLost);
        Assert.AreEqual(1, lost);
        Assert.AreEqual(GameSession.MaxMistakes, s.Mistakes);
    }

    [Test]
    public void Strict_AfterLosing_PlacingIsRefused()
    {
        GameSession s = NewStrict();
        int cell = FindEmpty(s);
        s.Select(cell);
        for (int i = 0; i < GameSession.MaxMistakes; i++) s.Place(Wrong(cell));

        Assert.IsFalse(s.Place(Correct(cell)));
    }

    [Test]
    public void Strict_EraseAndUndo_AreDisabled()
    {
        GameSession s = NewStrict();
        int cell = FindEmpty(s);
        s.Select(cell);
        s.Place(Correct(cell));

        Assert.IsFalse(s.Erase());
        Assert.IsFalse(s.CanUndo);
        Assert.AreEqual(Correct(cell), s.Get(cell));
    }

    [Test]
    public void Strict_FillingTheSolution_WinsWithoutMistakes()
    {
        GameSession s = NewStrict();

        FillWithSolution(s);

        Assert.IsTrue(s.IsWon);
        Assert.AreEqual(0, s.Mistakes);
    }
}