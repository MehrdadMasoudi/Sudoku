using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridView : MonoBehaviour
{
    [SerializeField] private Transform cellsRoot;

    [Header("Text")]
    [SerializeField] private Color givenColor = new Color(0.12f, 0.16f, 0.27f);
    [SerializeField] private Color playerColor = new Color(0.18f, 0.44f, 0.87f);
    [SerializeField] private Color noteColor = new Color(0.42f, 0.48f, 0.60f);

    [Header("Cell backgrounds")]
    [SerializeField] private Color normalBackground = Color.white;
    [SerializeField] private Color relatedBackground = new Color(0.89f, 0.91f, 0.96f);
    [SerializeField] private Color sameDigitBackground = new Color(0.74f, 0.82f, 0.96f);
    [SerializeField] private Color selectedBackground = new Color(0.56f, 0.70f, 0.95f);
    [SerializeField] private Color wrongBackground = new Color(0.96f, 0.73f, 0.73f);

    private Text[] digits;
    private Image[] backgrounds;
    private Button[] buttons;
    private Text[][] notes;
    private GameSession session;
    private bool showingWrong;
    private int flashCell = -1;
    private float flashUntil;

    private void Awake()
    {
        digits = new Text[Board.CellCount];
        backgrounds = new Image[Board.CellCount];
        buttons = new Button[Board.CellCount];
        notes = new Text[Board.CellCount][];

        for (int i = 0; i < Board.CellCount; i++)
        {
            Transform cell = cellsRoot.GetChild(i);
            digits[i] = cell.Find("Digit").GetComponent<Text>();
            backgrounds[i] = cell.GetComponent<Image>();
            buttons[i] = cell.GetComponent<Button>();
            notes[i] = new Text[Board.Size + 1];
        }
    }

    private void Update()
    {
        if (flashCell < 0 || Time.unscaledTime < flashUntil) return;
        flashCell = -1;
        if (session != null) Render();
    }

    public void Bind(GameSession newSession)
    {
        if (session != null) session.Changed -= OnChanged;
        session = newSession;
        session.Changed += OnChanged;

        for (int i = 0; i < Board.CellCount; i++)
        {
            int index = i;
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => session.Select(index));
        }

        showingWrong = false;
        flashCell = -1;
        Render();
    }

    public void ShowWrongCells()
    {
        showingWrong = true;
        Render();
    }

    public void FlashCell(int index)
    {
        flashCell = index;
        flashUntil = Time.unscaledTime + 0.45f;
        Render();
    }

    public void Render(Board board)
    {
        for (int i = 0; i < Board.CellCount; i++)
        {
            int value = board.Get(i);
            digits[i].text = value == 0 ? string.Empty : value.ToString();
        }
    }

    private void OnChanged()
    {
        showingWrong = false;
        Render();
    }

    private void Render()
    {
        int selected = session.SelectedCell;
        int selectedDigit = selected >= 0 ? session.Get(selected) : 0;
        HashSet<int> wrong = showingWrong ? new HashSet<int>(session.GetWrongCells()) : null;

        for (int i = 0; i < Board.CellCount; i++)
        {
            int value = session.Get(i);
            digits[i].text = value == 0 ? string.Empty : value.ToString();
            digits[i].color = session.IsGiven(i) ? givenColor : playerColor;
            backgrounds[i].color = BackgroundFor(i, selected, selectedDigit, value, wrong);
            RenderNotes(i, value);
        }
    }

    private Color BackgroundFor(int index, int selected, int selectedDigit, int value, HashSet<int> wrong)
    {
        if (index == flashCell && Time.unscaledTime < flashUntil) return wrongBackground;
        if (index == selected) return selectedBackground;
        if (wrong != null && wrong.Contains(index)) return wrongBackground;

        if (selected >= 0)
        {
            if (selectedDigit != 0 && value == selectedDigit) return sameDigitBackground;

            bool related = Board.GetRow(index) == Board.GetRow(selected)
                || Board.GetColumn(index) == Board.GetColumn(selected)
                || Board.GetBox(index) == Board.GetBox(selected);
            if (related) return relatedBackground;
        }

        return normalBackground;
    }

    private void RenderNotes(int index, int value)
    {
        for (int digit = 1; digit <= Board.Size; digit++)
        {
            bool show = value == 0 && session.HasNote(index, digit);

            if (notes[index][digit] == null)
            {
                if (!show) continue;
                notes[index][digit] = CreateNote(index, digit);
            }

            notes[index][digit].gameObject.SetActive(show);
        }
    }

    private Text CreateNote(int index, int digit)
    {
        int row = (digit - 1) / 3;
        int column = (digit - 1) % 3;

        GameObject go = new GameObject("Note" + digit, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(backgrounds[index].transform, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(column / 3f, 1f - (row + 1) / 3f);
        rect.anchorMax = new Vector2((column + 1) / 3f, 1f - row / 3f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = go.GetComponent<Text>();
        text.font = digits[index].font;
        text.text = digit.ToString();
        text.color = noteColor;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize = 50;
        text.raycastTarget = false;
        return text;
    }
}
