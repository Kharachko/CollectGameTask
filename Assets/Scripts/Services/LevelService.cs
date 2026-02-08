using System;

public class LevelService
{
    public event Action OnLevelStarted;
    public event Action<int, float> OnLevelCompleted;
    
    private float _levelStartTime;
    private bool _isLevelActive;
    
    public bool IsLevelActive => _isLevelActive;
    
    public void StartLevel()
    {
        _levelStartTime = UnityEngine.Time.time;
        _isLevelActive = true;
        OnLevelStarted?.Invoke();
    }
    
    public void CompleteLevel(int finalScore)
    {
        if (!_isLevelActive) return;
        
        _isLevelActive = false;
        float timeSpent = UnityEngine.Time.time - _levelStartTime;
        
        UnityEngine.Debug.Log($"LEVEL COMPLETED | Score: {finalScore} | Time: {timeSpent:F2}s");
        
        OnLevelCompleted?.Invoke(finalScore, timeSpent);
    }
    
    public void ResetLevel()
    {
        _isLevelActive = false;
        _levelStartTime = 0f;
    }
}