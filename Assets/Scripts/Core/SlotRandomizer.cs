using UnityEngine;

public class SlotRandomizer
{
    public SpinResult GenerateResult(SymbolDatabase database)
    {
        SymbolType[] results = new SymbolType[3];

        for (int i = 0; i < results.Length; i++)
        {
            int randomIndex = Random.Range(0, database.symbols.Count);

            results[i] = database.symbols[randomIndex].symbolType;
        }

        return new SpinResult(results);
    }
}