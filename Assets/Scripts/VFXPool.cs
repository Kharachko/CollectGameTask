using UnityEngine;
using System.Collections.Generic;

public class VFXPool : MonoBehaviour
{
    public static VFXPool Instance;

    [SerializeField] private GameObject _prefab;
    [SerializeField] private int _poolSize = 20; 

    private Queue<GameObject> _pool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject obj = Instantiate(_prefab, transform);
            obj.SetActive(false);
            if (!obj.GetComponent<AutoDisable>()) obj.AddComponent<AutoDisable>();
            _pool.Enqueue(obj);
        }
    }

    public void Spawn(Vector3 position, Color color)
    {
        if (_pool.Count == 0) return;

        GameObject effect = _pool.Dequeue();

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