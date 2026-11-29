using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ControlsView : MonoBehaviour
{
    [SerializeField] private GridView grid;
    [SerializeField] private Button[] padButtons;
    [SerializeField] private Button undoButton;
    [SerializeField] private Button eraseButton;
    [SerializeField] private Button notesButton;
    [SerializeField] private Button hintButton;
    [SerializeField] private Button checkButton;

    [Header("Notes button")]
    [SerializeField] private Color notesOnColor = new Color(0.18f, 0.44f, 0.87f);
    [SerializeField] private Color notesOffColor = new Color(0.87f, 0.89f, 0.94f);

    [Header("Notes button")]
    [SerializeField] private float unavailableAlpha = 0.35f;
    private GameSession session;
    private bool notesMode;

    public void Bind(GameSession newSession)
    {
        if (session != null) session.Changed -= Refresh;
        session = newSession;
        session.Changed += Refresh;
        notesMode = false;

        for (int i = 0; i < padButtons.Length; i++)
        {
            int digit = i + 1;
            Wire(padButtons[i], () => PlaceDigit(digit));
        }

        Wire(undoButton, () => session.Undo());
        Wire(eraseButton, () => session.Erase());
        Wire(notesButton, ToggleNotes);
        Wire(hintButton, () => session.UseHint());
        Wire(checkButton, () => grid.ShowWrongCells());

        Refresh();
    }

    private static void Wire(Button button, UnityAction action)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    private void PlaceDigit(int digit)
    {
        if (session.IsOver || session.IsPaused) return;

        if (notesMode)
        {
            session.ToggleNote(digit);
            return;
        }

        int cell = session.SelectedCell;
        int mistakesBefore = session.Mistakes;
        session.Place(digit);

        if (session.Mistakes > mistakesBefore) grid.FlashCell(cell);
    }

    private void ToggleNotes()
    {
        notesMode = !notesMode;
        Refresh();
    }

    private void Refresh()
    {
        bool classic = session.Mode == GameMode.Classic;
        SetUnavailable(undoButton, !classic);
        SetUnavailable(eraseButton, !classic);
        SetUnavailable(checkButton, !classic);

        undoButton.interactable = classic && session.CanUndo;
        eraseButton.interactable = classic;
        checkButton.interactable = classic;

        for (int i = 0; i < padButtons.Length; i++)
            padButtons[i].interactable = session.DigitCount(i + 1) < Board.Size;

        ((Image)notesButton.targetGraphic).color = notesMode ? notesOnColor : notesOffColor;
    }
    private void SetUnavailable(Button button, bool unavialble)
    {
        CanvasGroup group = button.GetComponent<CanvasGroup>();
        if (group == null) group = button.gameObject.AddComponent<CanvasGroup>();
        group.alpha = unavialble ? unavailableAlpha : 1f;
    }
}
