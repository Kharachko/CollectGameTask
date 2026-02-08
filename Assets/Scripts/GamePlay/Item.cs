using System;
using UnityEngine;

public class Item : MonoBehaviour, ICollectable
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private Collider _collider;

    private ItemData _data;
    private bool _isCollected = false;

    public event Action<ICollectable> OnCollected;

    public ItemData Data => _data;
    public int ScoreValue => _data != null ? _data.ScoreValue : 0;
    public Transform Transform => transform;
    public bool IsCollected => _isCollected;

    public void Initialize(ItemData data)
    {
        _data = data;
        _isCollected = false;

        if (_renderer != null)
        {
            if (data.Icon != null)
                _renderer.sprite = data.Icon;

            _renderer.color = data.Tint;
        }

        transform.localScale = Vector3.one * data.VisualScale;

        if (_collider != null)
        {
            if (_collider is SphereCollider sphere)
            {
                sphere.radius = data.ColliderRadius;
            }
            else if (_collider is BoxCollider box)
            {
                box.size = Vector3.one * (data.ColliderRadius * 2);
            }
        }
    }

    public void Collect()
    {
        if (_isCollected) return; 

        _isCollected = true;

        OnCollected?.Invoke(this);

        // VFX spawning now handled by PlayerController
        Destroy(gameObject);
    }

    // Keep old methods for backward compatibility (optional - can remove if not used elsewhere)
    public int GetScoreValue() => ScoreValue;
    public ItemData GetData() => Data;
}