
public class WinEvaluator
{
    public bool CheckWin(SpinResult result)
    {
        SymbolType[] symbols = result.symbols;

        if (symbols.Length != 3)
            return false;

        if (symbols[0] == symbols[1] &&
            symbols[1] == symbols[2])
        {
            return true;
        }

        return false;
    }
}
