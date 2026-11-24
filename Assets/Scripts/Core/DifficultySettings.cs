using System;

public class DifficultySettings
{
    public static int GetClues(Difficulty difficulty)
    {
        switch (difficulty)
        {
            case Difficulty.Beginner: return 45;
            case Difficulty.Easy: return 38;
            case Difficulty.Medium: return 32;
            case Difficulty.Hard: return 27;
            case Difficulty.Expert: return 24;
            default: throw new ArgumentOutOfRangeException(nameof(difficulty));
        }
    }
}
