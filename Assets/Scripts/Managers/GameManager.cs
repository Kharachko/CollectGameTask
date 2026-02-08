using UnityEngine.SceneManagement;
using VContainer.Unity;

public class GameManager : IStartable
{
    private readonly GameConfig _config;
    private readonly ScoreService _scoreService;
    private readonly LevelService _levelService;
    private readonly ItemSpawner _itemSpawner;
    
    private int _collectedCount;
    
    // Constructor Injection - VContainer automatically provides these
    public GameManager(
        GameConfig config,
        ScoreService scoreService,
        LevelService levelService,
        ItemSpawner itemSpawner)
    {
        _config = config;
        _scoreService = scoreService;
        _levelService = levelService;
        _itemSpawner = itemSpawner;
    }
    
    // Called automatically by VContainer
    void IStartable.Start()
    {
        // Subscribe to events
        _levelService.OnLevelStarted += OnLevelStarted;
        _scoreService.OnScoreChanged += OnScoreChanged;
    }
    
    
    private void OnLevelStarted()
    {
        _collectedCount = 0;
        _itemSpawner.SpawnItems();
    }
    
    private void OnScoreChanged(int totalScore)
    {
        _collectedCount++;
        
        if (_collectedCount >= _config.TargetCount)
        {
            _levelService.CompleteLevel(totalScore);
        }
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}