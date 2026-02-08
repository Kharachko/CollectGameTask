using System;
using UnityEngine;

public interface ICollectable
{
    event Action<ICollectable> OnCollected;
    
    ItemData Data { get; }
    int ScoreValue { get; }
    Transform Transform { get; }
    bool IsCollected { get; }
    
    void Collect();
}