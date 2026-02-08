using System;

public class ScoreService
{
    public event Action<int> OnScoreChanged;
    
    private int _currentScore;
    
    public int CurrentScore => _currentScore;
    
    public void AddScore(int amount)
    {
        _currentScore += amount;
        OnScoreChanged?.Invoke(_currentScore);
    }
    
    public void ResetScore()
    {
        _currentScore = 0;
        OnScoreChanged?.Invoke(_currentScore);
    }
}