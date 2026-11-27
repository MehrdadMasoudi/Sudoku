using UnityEngine;

public class SudokuStarter : MonoBehaviour
{
    [SerializeField] private GridView grid;
    [SerializeField] private Difficulty difficulty = Difficulty.Easy;
    [SerializeField] private GameMode mode = GameMode.Classic;
    [SerializeField] private bool randomSeed = true;
    [SerializeField] private int seed = 123;

    private void Start()
    {
        int chosenSeed = randomSeed ? Random.Range(1, int.MaxValue) : seed;
        grid.Bind(new GameSession(chosenSeed, difficulty, mode));
    }
}
