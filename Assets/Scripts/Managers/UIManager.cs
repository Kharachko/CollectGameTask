using UnityEngine;
using TMPro;
using UnityEngine.UI;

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

    [Header("Dependencies")]
    [SerializeField] private GameManager _gameManager;

    void Start()
    {
        ShowMenu();

        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(OnStartClicked);

        _restartButton.onClick.RemoveAllListeners();
        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    private void OnEnable()
    {
        GameEvents.OnScoreChanged += UpdateScoreUI;
        GameEvents.OnLevelCompleted += ShowWinScreen; 
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= UpdateScoreUI;
        GameEvents.OnLevelCompleted -= ShowWinScreen;
    }

    private void OnStartClicked()
    {
        _menuPanel.SetActive(false);
        _gamePanel.SetActive(true);
        _restartPanel.SetActive(false);
        if (_joystick != null) _joystick.SetActive(true);

        GameEvents.TriggerGameStarted();
        UpdateScoreUI(0);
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
        if (_joystick != null) _joystick.SetActive(false);
    }

    private void UpdateScoreUI(int score)
    {
        _scoreText.text = $"Score: {score}";
    }

    private void ShowWinScreen(int score, float time)
    {
        _gamePanel.SetActive(false);
        _restartPanel.SetActive(true);

        if (_joystick != null) _joystick.SetActive(false);

        if (_finalResultText != null)
        {
            _finalResultText.text = $"Level Finished!\nScore: {score}\nTime: {time:F2}s";
        }
    }
}