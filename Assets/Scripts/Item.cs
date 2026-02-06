using UnityEngine;

public class Item : MonoBehaviour, ICollectable
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private Collider _collider; 

    private ItemData _data;

    public void Initialize(ItemData data)
    {
        _data = data;

        if (_renderer != null)
        {
            if (data.Icon != null) _renderer.sprite = data.Icon;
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
        if (VFXPool.Instance != null && _data != null)
        {
            VFXPool.Instance.Spawn(transform.position, _data.Tint);
        }

        Destroy(gameObject);
    }

    public int GetScoreValue() 
    {
        return _data != null ? _data.ScoreValue : 0;
    }

    public ItemData GetData() 
    {
        return _data;
    }
}