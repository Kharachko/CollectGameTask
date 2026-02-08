using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Visuals")]
    public Sprite Icon;
    public Color Tint = Color.white;
    public float VisualScale = 1f;    
    public GameObject PickupVFX;

    [Header("Physics")]
    public float ColliderRadius = 0.5f;

    [Header("Gameplay")]
    public int ScoreValue = 1;

    [Header("Buffs")]
    public float SpeedMultiplier = 1f;
    public float SizeMultiplier = 1f;
    public float Duration = 5f;
}