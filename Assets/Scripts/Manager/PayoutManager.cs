
using System.Collections.Generic;

public class PayoutManager
{
    private Dictionary<SymbolType, int> multipliers =
        new Dictionary<SymbolType, int>()
        {
            { SymbolType.Seven, 10 },
            { SymbolType.Cherries, 5 },
            { SymbolType.Bell, 3 },
            { SymbolType.BAR, 2 }
        };

    public int CalculatePayout(SpinResult result, int bet)
    {
        if (result.symbols.Length != 3)
            return 0;

        SymbolType winningSymbol = result.symbols[0];

        if (result.symbols[1] != winningSymbol ||
            result.symbols[2] != winningSymbol)
        {
            return 0;
        }

        if (!multipliers.TryGetValue(winningSymbol, out int multiplier))
            return 0;

        return bet * multiplier;
    }
}
