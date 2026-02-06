using System;

public static class GameEvents
{
    public static event Action<int> OnScoreChanged;
    public static event Action<int, float> OnLevelCompleted;
    public static event Action OnGameStarted;

    public static void TriggerScoreChanged(int newScore) => OnScoreChanged?.Invoke(newScore);

    public static void TriggerLevelCompleted(int finalScore, float timeSpent)
    {
        OnLevelCompleted?.Invoke(finalScore, timeSpent);
    }

    public static void TriggerGameStarted()
    {
        OnGameStarted?.Invoke();

    }
}