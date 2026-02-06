using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameConfig _config;
    [SerializeField] private Item _itemPrefab;
    [SerializeField] private Transform _itemsContainer;
    

    private int _collectedCount;

    private void OnEnable()
    {
        GameEvents.OnGameStarted += StartLevel;
        GameEvents.OnScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStarted -= StartLevel;
        GameEvents.OnScoreChanged -= OnScoreChanged;
    }

    private void StartLevel()
    {
        foreach (Transform child in _itemsContainer) Destroy(child.gameObject);
        _collectedCount = 0;
        SpawnItems();
    }

    private void SpawnItems()
    {
        if (_config.PossibleItems == null || _config.PossibleItems.Count == 0) 
        {
            Debug.LogError("List of items in GameConfig is empty!");
            return;
        }

        for (int i = 0; i < _config.TargetCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-_config.SpawnAreaSize.x/2, _config.SpawnAreaSize.x/2),
                1f,
                Random.Range(-_config.SpawnAreaSize.y/2, _config.SpawnAreaSize.y/2)
            );

            Item newItem = Instantiate(_itemPrefab, pos, Quaternion.identity, _itemsContainer);
            
            ItemData randomData = _config.PossibleItems[Random.Range(0, _config.PossibleItems.Count)];
            
            newItem.Initialize(randomData);
        }
    }

    private void OnScoreChanged(int totalScore)
    {
        _collectedCount++;
        if (_collectedCount >= _config.TargetCount)
        {
            float timeSpent = Time.timeSinceLevelLoad;
            GameEvents.TriggerLevelCompleted(totalScore, timeSpent);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}