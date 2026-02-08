using UnityEngine;
using TMPro;
using UnityEngine.UI;
using VContainer;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _restartPanel;
    
    [Header("Interactive Elements")]
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _finalResultText;
    [SerializeField] private GameObject _joystick;
    
    private ScoreService _scoreService;
    private LevelService _levelService;
    private GameManager _gameManager;
    
    // Method Injection - called by VContainer after creation
    [Inject]
    public void Construct(ScoreService scoreService, LevelService levelService, GameManager gameManager)
    {
        _scoreService = scoreService;
        _levelService = levelService;
        _gameManager = gameManager;
    }
    
    void Start()
    {
        ShowMenu();
        
        // Setup buttons
        if (_startButton != null)
        {
            _startButton.onClick.RemoveAllListeners();
            _startButton.onClick.AddListener(OnStartClicked);
        }
        else
        {
            Debug.LogError("Start button is not set");
        }
        
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveAllListeners();
            _restartButton.onClick.AddListener(OnRestartClicked);
        }
        else
        {
            Debug.LogError("Restart button is not set");
        }
    }
    
    private void OnEnable()
    {
        if (_scoreService != null)
            _scoreService.OnScoreChanged += UpdateScoreUI;
        
        if (_levelService != null)
            _levelService.OnLevelCompleted += ShowWinScreen;
    }
    
    private void OnDisable()
    {
        if (_scoreService != null)
            _scoreService.OnScoreChanged -= UpdateScoreUI;
        
        if (_levelService != null)
            _levelService.OnLevelCompleted -= ShowWinScreen;
    }
    
    private void OnStartClicked()
    {
        _menuPanel.SetActive(false);
        _gamePanel.SetActive(true);
        _restartPanel.SetActive(false);
        
        if (_joystick != null) 
            _joystick.SetActive(true);
        
        _scoreService.ResetScore();
        _levelService.StartLevel();
    }
    
    private void OnRestartClicked()
    {
        _gameManager.RestartGame();
    }
    
    private void ShowMenu()
    {
        _menuPanel.SetActive(true);
        _gamePanel.SetActive(false);
        _restartPanel.SetActive(false);
        
        if (_joystick != null) 
            _joystick.SetActive(false);
    }
    
    private void UpdateScoreUI(int score)
    {
        if (_scoreText != null)
            _scoreText.text = $"Score: {score}";
    }
    
    private void ShowWinScreen(int score, float time)
    {
        _gamePanel.SetActive(false);
        _restartPanel.SetActive(true);
        
        if (_joystick != null) 
            _joystick.SetActive(false);
        
        if (_finalResultText != null)
        {
            _finalResultText.text = $"Level Finished!\nScore: {score}\nTime: {time:F2}s";
        }
    }
}