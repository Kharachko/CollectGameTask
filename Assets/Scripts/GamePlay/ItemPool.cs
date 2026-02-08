using UnityEngine;
using System.Collections.Generic;

public class ItemPool
{
    private readonly Item _prefab;
    private readonly Transform _container;
    private readonly Queue<Item> _availableItems;
    private readonly List<Item> _allItems;
    
    public ItemPool(Item prefab, Transform container, int initialSize)
    {
        _prefab = prefab;
        _container = container;
        _availableItems = new Queue<Item>(initialSize);
        _allItems = new List<Item>(initialSize);
        
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewItem();
        }
    }
    
    private Item CreateNewItem()
    {
        Item item = Object.Instantiate(_prefab, _container);
        item.gameObject.SetActive(false);
        item.OnCollected += OnItemCollected;
        
        _allItems.Add(item);
        _availableItems.Enqueue(item);
        
        return item;
    }
    
    public Item Get(Vector3 position, ItemData data)
    {
        Item item;
        if (_availableItems.Count > 0)
        {
            item = _availableItems.Dequeue();
        }
        else
        {
            item = CreateNewItem();
        }
    
        item.transform.position = position;
        item.Initialize(data);
        item.gameObject.SetActive(true);
        
        return item;
    }
    
    private void OnItemCollected(ICollectable collectable)
    {
        if (collectable is Item item)
        {
            _availableItems.Enqueue(item);
        }
    }
    
    public void ReturnAll()
    {
        foreach (Item item in _allItems)
        {
            if (item.gameObject.activeSelf)
            {
                item.gameObject.SetActive(false);
                _availableItems.Enqueue(item);
            }
        }
    }
}