
using UnityEngine;

[CreateAssetMenu(fileName = "NewSymbolData", menuName = "Slot Machine/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [Header("Symbol Information")]
    public SymbolType symbolType;
    public Sprite symbolSprite;

    [Header("Symbol Configuration")]
    [Range(0f, 100f)]
    public float probability;

    public int payoutMultiplier;
}
