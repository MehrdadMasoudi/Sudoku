using System;
using System.Collections.Generic;

public enum GameMode { Classic, Strict }

public class GameSession
{
    private struct NoteChange
    {
        public int Index;
        public int OldNotes;
    }
    private class Move
    {
        public int Index;
        public int OldValue;
        public readonly List<NoteChange> NoteChanges = new List<NoteChange>();
    }

    public const int MaxMistakes = 3;

    private readonly Board current;
    private readonly Board solution;
    private readonly bool[] isGiven;
    private readonly int[] notes = new int[Board.CellCount];
    private readonly Stack<Move> history = new Stack<Move>();

    private double elapsedSeconds;

    public int Seed { get; }
    public Difficulty Difficulty { get; }
    public GameMode Mode { get; }
    // when nothing is selected on selected cell = -1
    public int SelectedCell { get; private set; } = -1;
    public int Mistakes { get; private set; }
    public int HintsUsed { get; private set; }
    public float ElapsedSeconds => (float)elapsedSeconds;
    public bool IsPaused { get; private set; }
    public bool IsWon { get; private set; }

    public bool IsLost
    {
        get { return Mode == GameMode.Strict && Mistakes >= MaxMistakes; }
    }

    public bool IsOver
    {
        get { return IsWon || IsLost; }
    }

    public bool CanUndo
    {
        get { return Mode == GameMode.Classic && history.Count > 0 && !IsOver; }
    }

    public event Action Changed;
    public event Action Won;
    public event Action Lost;

    public GameSession(int seed, Difficulty difficulty, GameMode mode)
    {
        Seed = seed;
        Difficulty = difficulty;
        Mode = mode;

        current = SudokuGenerator.GeneratePuzzle(seed, difficulty);
        solution = SudokuGenerator.GenerateFullGrid(seed);

        isGiven = new bool[Board.CellCount];
        for (int i = 0; i < Board.CellCount; i++)
            isGiven[i] = current.Get(i) != 0;
    }

    // reading the states

    public int Get(int index) { return current.Get(index); }

    public bool IsGiven(int index) { return isGiven[index]; }

    public bool HasNote(int index, int digit)
    {
        return (notes[index] & (1 << digit)) != 0;
    }

    // checking for conflicts and infrigment in so=udoku rules -- same concept as the solver
    public bool HasConflict(int index)
    {
        int value = current.Get(index);
        if (value == 0) return false;
        return !SudokuValidator.CanPlaceIgnoringSelf(current, index, value);
    }

    // Cells where the player's digit differs from the solution.
    public List<int> GetWrongCells()
    {
        List<int> wrong = new List<int>();
        for (int i = 0; i < Board.CellCount; i++)
        {
            int value = current.Get(i);
            if (value != 0 && value != solution.Get(i))
                wrong.Add(i);
        }
        return wrong;
    }

    public bool IsFull()
    {
        for (int i = 0; i < Board.CellCount; i++)
            if (current.Get(i) == 0) return false;
        return true;
    }

    public bool IsSolved()
    {
        for (int i = 0; i < Board.CellCount; i++)
            if (current.Get(i) != solution.Get(i)) return false;
        return true;
    }

    // How many times this digit is on the board
    public int DigitCount(int digit)
    {
        int count = 0;
        for (int i = 0; i < Board.CellCount; i++)
            if (current.Get(i) == digit) count++;
        return count;
    }

    public bool IsRowComplete(int row)
    {
        for (int column = 0; column < Board.Size; column++)
        {
            int i = row * Board.Size + column;
            if (current.Get(i) != solution.Get(i)) return false;
        }
        return true;
    }
    public bool IsColumnComplete(int column)
    {
        for (int row = 0; row < Board.Size; row++)
        {
            int i = row * Board.Size + column;
            if (current.Get(i) != solution.Get(i)) return false;
        }
        return true;
    }

    public bool IsBoxComplete(int box)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            if (Board.GetBox(i) != box) continue;
            if (current.Get(i) != solution.Get(i)) return false;
        }
        return true;
    }

    // actions

    public void Select(int index)
    {
        if (index < 0 || index >= Board.CellCount)
            throw new ArgumentOutOfRangeException(nameof(index));

        SelectedCell = index;
        Changed?.Invoke();
    }

    // Puts a digit 1-9 in the selected cell - Returns false if it was not placed
    public bool Place(int digit)
    {
        if (IsOver) return false;
        if (digit < 1 || digit > Board.Size) return false;

        if (Mode == GameMode.Strict) return PlaceStrict(digit);
        return SetSelected(digit);
    }

    // Clears the selected cell for Classic mode 
    public bool Erase()
    {
        if (IsOver) return false;
        if (Mode == GameMode.Strict) return false;
        return SetSelected(0);
    }

    // Adds or removes a pencil note in the selected (empty) cell.
    public bool ToggleNote(int digit)
    {
        if (IsOver) return false;
        if (digit < 1 || digit > Board.Size) return false;
        if (!CanEditSelected()) return false;
        if (current.Get(SelectedCell) != 0) return false;

        // Only record undo history when it can actually be undone 
        if (Mode == GameMode.Classic)
        {
            Move move = new Move { Index = SelectedCell, OldValue = 0 };
            move.NoteChanges.Add(new NoteChange { Index = SelectedCell, OldNotes = notes[SelectedCell] });
            history.Push(move);
        }

        notes[SelectedCell] ^= 1 << digit;      // flip that bit
        Changed?.Invoke();
        return true;
    }

    // Fills one cell with its correct digit then Returns the cell or -1 if nothing needed it
    public int UseHint()
    {
        if (IsOver) return -1;

        int target = FindHintTarget();
        if (target == -1) return -1;

        SelectedCell = target;
        ApplyValue(target, solution.Get(target));
        HintsUsed++;
        Notify();
        return target;
    }

    public void Undo()
    {
        if (!CanUndo) return;

        Move move = history.Pop();
        current.Set(move.Index, move.OldValue);

        foreach (NoteChange change in move.NoteChanges)
            notes[change.Index] = change.OldNotes;

        SelectedCell = move.Index;
        Changed?.Invoke();
    }

    // timer

    // The UI calls this every frame with Time.deltaTime.
    public void Tick(float deltaSeconds)
    {
        if (IsPaused || IsOver) return;
        elapsedSeconds += deltaSeconds;
    }

    public void Pause() { IsPaused = true; }
    public void Resume() { IsPaused = false; }

    // internals

    private bool CanEditSelected()
    {
        return SelectedCell != -1 && !isGiven[SelectedCell];
    }

    private bool SetSelected(int value)
    {
        if (!CanEditSelected()) return false;
        if (current.Get(SelectedCell) == value) return false;

        ApplyValue(SelectedCell, value);
        Notify();
        return true;
    }

    private bool PlaceStrict(int digit)
    {
        if (!CanEditSelected()) return false;
        if (current.Get(SelectedCell) != 0) return false;

        if (digit == solution.Get(SelectedCell))
            return SetSelected(digit);

        Mistakes++;
        Changed?.Invoke();
        if (IsLost) Lost?.Invoke();
        return false;
    }

    // The place where a digit is written - clears notes and records undo data
    private void ApplyValue(int index, int value)
    {
        Move move = new Move
        {
            Index = index,
            OldValue = current.Get(index)
        };

        if (value != 0)
        {
            ClearNotes(move, index, ~0);

            int bit = 1 << value;
            foreach (int peer in SudokuValidator.GetPeers(index))
            {
                if ((notes[peer] & bit) != 0)
                    ClearNotes(move, peer, bit);
            }
        }

        current.Set(index, value);
        history.Push(move);
    }

    // Removes the bits in mask from a cell's notesand storing the old notes for undo
    private void ClearNotes(Move move, int index, int mask)
    {
        if (notes[index] == 0) return;

        move.NoteChanges.Add(new NoteChange { Index = index, OldNotes = notes[index] });
        notes[index] &= ~mask;
    }

    private void Notify()
    {
        Changed?.Invoke();

        if (!IsWon && IsSolved())
        {
            IsWon = true;
            Won?.Invoke();
        }
    }

    private int FindHintTarget()
    {
        if (SelectedCell != -1 && NeedsHint(SelectedCell)) return SelectedCell;

        for (int i = 0; i < Board.CellCount; i++)
            if (NeedsHint(i)) return i;

        return -1;
    }

    private bool NeedsHint(int index)
    {
        return !isGiven[index] && current.Get(index) != solution.Get(index);
    }
}