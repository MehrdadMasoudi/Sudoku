using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [Header("Views")]
    [SerializeField] private MenuView menu;
    [SerializeField] private GridView grid;
    [SerializeField] private ControlsView controls;
    [SerializeField] private HudView hud;

    [Header("Screens")]
    [SerializeField] private GameObject menuScreen;
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject endScreen;

    [Header("Buttons")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseMenuButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button endMenuButton;

    [Header("End screen")]
    [SerializeField] private Text endTitle;
    [SerializeField] private Text endDetails;

    private GameSession session;

    private void Awake()
    {
        menu.PlayRequested += (difficulty, mode) => StartGame(NewSeed(), difficulty, mode);
        menu.DailyRequested += () => StartGame(DailySeed(), Difficulty.Medium, GameMode.Classic);

        pauseButton.onClick.AddListener(PauseGame);
        resumeButton.onClick.AddListener(ResumeGame);
        pauseMenuButton.onClick.AddListener(ShowMenu);
        newGameButton.onClick.AddListener(NewGame);
        endMenuButton.onClick.AddListener(ShowMenu);
    }

    private void Start()
    {
        ShowMenu();
    }

    private void Update()
    {
        if (session == null || !gameScreen.activeSelf) return;

        session.Tick(Time.deltaTime);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && session != null && gameScreen.activeSelf) PauseGame();
    }

    private void StartGame(int seed, Difficulty difficulty, GameMode mode)
    {
        if (session != null)
        {
            session.Won -= OnWon;
            session.Lost -= OnLost;
        }

        session = new GameSession(seed, difficulty, mode);
        session.Won += OnWon;
        session.Lost += OnLost;

        menuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        endScreen.SetActive(false);
        gameScreen.SetActive(true);

        grid.Bind(session);
        controls.Bind(session);
        hud.Bind(session);
    }

    private void NewGame()
    {
        StartGame(NewSeed(), session.Difficulty, session.Mode);
    }

    private void ShowMenu()
    {
        gameScreen.SetActive(false);
        pauseScreen.SetActive(false);
        endScreen.SetActive(false);
        menuScreen.SetActive(true);
    }

    private void PauseGame()
    {
        if (session == null || session.IsOver) return;
        session.Pause();
        pauseScreen.SetActive(true);
    }

    private void ResumeGame()
    {
        session.Resume();
        pauseScreen.SetActive(false);
    }

    private void OnWon()
    {
        string details = $"Time {HudView.FormatTime(session.ElapsedSeconds)}\nHints used: {session.HintsUsed}";
        if (session.Mode == GameMode.Strict) details += $"\nMistakes: {session.Mistakes}";
        ShowEnd("Solved!", details);
    }

    private void OnLost()
    {
        ShowEnd("Game over", $"Time {HudView.FormatTime(session.ElapsedSeconds)}\nYou made {GameSession.MaxMistakes} mistakes");
    }

    private void ShowEnd(string title, string details)
    {
        endTitle.text = title;
        endDetails.text = details;
        endScreen.SetActive(true);
    }

    private static int NewSeed()
    {
        return Random.Range(1, int.MaxValue);
    }

    private static int DailySeed()
    {
        System.DateTime now = System.DateTime.Now;
        return now.Year * 10000 + now.Month * 100 + now.Day;
    }
}
