using UnityEngine;
using System.Collections.Generic;

public class VFXPool : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private int _poolSize = 20;

    private Queue<GameObject> _pool = new Queue<GameObject>();

    void Awake()
    {
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject obj = Instantiate(_prefab, transform);
            obj.SetActive(false);
            
            _pool.Enqueue(obj);
        }
    }

    public void Spawn(Vector3 position, Color color)
    {
        if (_pool.Count == 0)
        {
            Debug.LogWarning("VFXPool is empty!");
            return;
        }

        GameObject effect = _pool.Dequeue();

        // Skip if already active
        if (effect.activeSelf)
        {
            _pool.Enqueue(effect);
            return;
        }

        effect.transform.position = position;

        var ps = effect.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.startColor = color;
        }

        effect.SetActive(true);
        _pool.Enqueue(effect);
    }
}