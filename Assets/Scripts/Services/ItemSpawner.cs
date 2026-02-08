using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner
{
    private readonly GameConfig _config;
    private readonly Item _itemPrefab;
    private readonly Transform _itemsContainer;
    
    private readonly List<Item> _spawnedItems = new List<Item>();
    
    public ItemSpawner(GameConfig config, Item itemPrefab, Transform itemsContainer)
    {
        _config = config;
        _itemPrefab = itemPrefab;
        _itemsContainer = itemsContainer;
    }
    
    public void SpawnItems()
    {
        ClearExistingItems();
        
        if (_config.PossibleItems == null || _config.PossibleItems.Count == 0)
        {
            Debug.LogError("List of items in GameConfig is empty!");
            return;
        }
        
        for (int i = 0; i < _config.TargetCount; i++)
        {
            Vector3 position = GetRandomSpawnPosition();
            Item newItem = Object.Instantiate(_itemPrefab, position, Quaternion.identity, _itemsContainer);
            
            ItemData randomData = _config.PossibleItems[Random.Range(0, _config.PossibleItems.Count)];
            newItem.Initialize(randomData);
            
            _spawnedItems.Add(newItem);
        }
    }
    
    public void ClearExistingItems()
    {
        foreach (var item in _spawnedItems)
        {
            if (item != null)
            {
                Object.Destroy(item.gameObject);
            }
        }
        _spawnedItems.Clear();
    }
    
    private Vector3 GetRandomSpawnPosition()
    {
        return new Vector3(
            Random.Range(-_config.SpawnAreaSize.x / 2, _config.SpawnAreaSize.x / 2),
            1f,
            Random.Range(-_config.SpawnAreaSize.y / 2, _config.SpawnAreaSize.y / 2)
        );
    }
}