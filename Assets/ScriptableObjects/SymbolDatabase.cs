using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SymbolDatabase", menuName = "Scriptable Objects/SymbolDatabase")]
public class SymbolDatabase : ScriptableObject
{
    public List<SymbolData> symbols;
}
