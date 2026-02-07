using UnityEngine;
using System.Collections;
using TMPro;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour, IMovable
{
    [Header("References")]
    [SerializeField] private Joystick _joystick;
    [SerializeField] private GameObject _visuals;
    [SerializeField] private GameConfig _config;
    [SerializeField] private TextMeshProUGUI _playerScoreText; 

    [Header("Animation Settings")]
    [SerializeField] private float _tweenDuration = 0.3f;
    [SerializeField] private Ease _scaleEase = Ease.OutBack;

    private Rigidbody _rb;
    private CapsuleCollider _collider;
    
    private SpriteRenderer _spriteRenderer;
    
    private float _currentSpeed;
    private Vector3 _defaultVisualScale;
    
    private float _defaultHeight;
    private float _defaultRadius;
    private Vector3 _defaultCenter;

    private int _score;
    private bool _canMove = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
        _currentSpeed = _config.PlayerDefaultSpeed;

        if (_visuals != null) 
        {
            _defaultVisualScale = _visuals.transform.localScale;
            
            _spriteRenderer = _visuals.GetComponent<SpriteRenderer>();
            
            if (_spriteRenderer == null)
            {
                _spriteRenderer = _visuals.GetComponentInChildren<SpriteRenderer>();
            }
        }
        
        _defaultHeight = _collider.height;
        _defaultRadius = _collider.radius;
        _defaultCenter = _collider.center;

        UpdateLocalScoreUI();
    }
    
    private void OnEnable() => GameEvents.OnGameStarted += EnableMovement;
    private void OnDisable() => GameEvents.OnGameStarted -= EnableMovement;

    private void EnableMovement()
    {
        _canMove = true;
        _score = 0;
        UpdateLocalScoreUI();
    }

    void FixedUpdate()
    {
        if (!_canMove || _joystick == null) return;
        
        Vector3 direction = new Vector3(_joystick.Horizontal, 0, _joystick.Vertical);
        Move(direction);
        KeepPlayerInBounds();
    }

    public void Move(Vector3 direction)
    {
        if (direction.magnitude > 0.1f)
        {
            Vector3 targetVelocity = direction.normalized * _currentSpeed;
            _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);

            if (_spriteRenderer != null)
            {
                if (direction.x < 0) 
                {
                    _spriteRenderer.flipX = false;
                }
                else if (direction.x > 0) 
                {
                    _spriteRenderer.flipX = true;
                }
            }
        }
        else
        {
            _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, 0);
        }
    }

    private void ApplyItemEffect(ItemData data)
    {
        StopAllCoroutines();
        StartCoroutine(EffectRoutine(data));
    }

    private IEnumerator EffectRoutine(ItemData data)
    {
        _currentSpeed = _config.PlayerDefaultSpeed * data.SpeedMultiplier;

        if (_visuals != null)
        {
            Vector3 targetScale = _defaultVisualScale * data.SizeMultiplier;
            _visuals.transform.DOKill();
            _visuals.transform.DOScale(targetScale, _tweenDuration).SetEase(_scaleEase);
        }

        float newHeight = _defaultHeight * data.SizeMultiplier;
        float newRadius = _defaultRadius * data.SizeMultiplier;
        _collider.height = newHeight;
        _collider.radius = newRadius;
        _collider.center = new Vector3(0, newHeight / 2f, 0);

        yield return new WaitForSeconds(data.Duration);

        _currentSpeed = _config.PlayerDefaultSpeed;
        
        if (_visuals != null)
        {
             _visuals.transform.DOKill();
             _visuals.transform.DOScale(_defaultVisualScale, _tweenDuration).SetEase(Ease.InBack);
        }

        _collider.height = _defaultHeight;
        _collider.radius = _defaultRadius;
        _collider.center = _defaultCenter;
    }

    private void KeepPlayerInBounds()
    {
        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Clamp(currentPos.x, -_config.PlayerLimits.x, _config.PlayerLimits.x);
        currentPos.z = Mathf.Clamp(currentPos.z, -_config.PlayerLimits.y, _config.PlayerLimits.y);
        transform.position = currentPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            ItemData data = item.GetData();
            
            _score += data.ScoreValue;
            GameEvents.TriggerScoreChanged(_score);
            UpdateLocalScoreUI();
            
            ApplyItemEffect(data);
            
            item.Collect();
        }
    }

    private void UpdateLocalScoreUI()
    {
        if (_playerScoreText != null) _playerScoreText.text = _score.ToString();
    }
}