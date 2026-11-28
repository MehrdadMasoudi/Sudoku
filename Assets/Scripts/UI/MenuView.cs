using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuView : MonoBehaviour
{
    [SerializeField] private Button[] difficultyButtons;
    [SerializeField] private Button classicButton;
    [SerializeField] private Button strictButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button dailyButton;

    [Header("Selection colors")]
    [SerializeField] private Color selectedColor = new Color(0.18f, 0.44f, 0.87f);
    [SerializeField] private Color normalColor = new Color(0.87f, 0.89f, 0.94f);

    private Difficulty[] levels;
    private Difficulty selectedDifficulty = Difficulty.Easy;
    private GameMode selectedMode = GameMode.Classic;

    public event Action<Difficulty, GameMode> PlayRequested;
    public event Action DailyRequested;

    private void Awake()
    {
        levels = (Difficulty[])Enum.GetValues(typeof(Difficulty));

        for (int i = 0; i < difficultyButtons.Length && i < levels.Length; i++)
        {
            Difficulty level = levels[i];
            difficultyButtons[i].onClick.AddListener(() =>
            {
                selectedDifficulty = level;
                Refresh();
            });
        }

        classicButton.onClick.AddListener(() =>
        {
            selectedMode = GameMode.Classic;
            Refresh();
        });

        strictButton.onClick.AddListener(() =>
        {
            selectedMode = GameMode.Strict;
            Refresh();
        });

        playButton.onClick.AddListener(() => PlayRequested?.Invoke(selectedDifficulty, selectedMode));
        dailyButton.onClick.AddListener(() => DailyRequested?.Invoke());

        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < difficultyButtons.Length && i < levels.Length; i++)
            Paint(difficultyButtons[i], levels[i] == selectedDifficulty);

        Paint(classicButton, selectedMode == GameMode.Classic);
        Paint(strictButton, selectedMode == GameMode.Strict);
    }

    private void Paint(Button button, bool selected)
    {
        ((Image)button.targetGraphic).color = selected ? selectedColor : normalColor;
    }
}
