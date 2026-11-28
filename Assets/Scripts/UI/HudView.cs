using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [SerializeField] private Text timerLabel;
    [SerializeField] private Text mistakesLabel;
    [SerializeField] private Text statusLabel;

    private GameSession session;
    private int shownSecond = -1;

    public void Bind(GameSession newSession)
    {
        if (session != null) session.Changed -= Refresh;
        session = newSession;
        session.Changed += Refresh;

        shownSecond = -1;
        Refresh();
        UpdateTimer();
    }

    public static string FormatTime(float seconds)
    {
        int total = (int)seconds;
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    private void Update()
    {
        if (session != null) UpdateTimer();
    }

    private void UpdateTimer()
    {
        int second = (int)session.ElapsedSeconds;
        if (second == shownSecond) return;
        shownSecond = second;
        timerLabel.text = FormatTime(session.ElapsedSeconds);
    }

    private void Refresh()
    {
        bool strict = session.Mode == GameMode.Strict;
        mistakesLabel.text = strict ? $"Mistakes {session.Mistakes}/{GameSession.MaxMistakes}" : string.Empty;
        statusLabel.text = StatusText();
    }

    private string StatusText()
    {
        if (session.Mode == GameMode.Classic && session.IsFull() && !session.IsWon)
            return "Something is not right. Tap Check.";
        if (session.HintsUsed > 0)
            return $"Hints used: {session.HintsUsed}";
        return string.Empty;
    }
}
