using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Config")]
public class GameConfig : ScriptableObject
{
    [Header("Level Settings")]
    public int TargetCount = 5;
    public Vector2 SpawnAreaSize = new Vector2(10f, 10f);
    public Vector2 PlayerLimits = new Vector2(9f, 9f);

    [Header("Items Pool")] 
    public List<ItemData> PossibleItems; 

    [Header("Player Settings")]
    public float PlayerDefaultSpeed = 6f;
    public float PlayerDefaultSize = 1f;
}