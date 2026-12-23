[System.Serializable]
public struct SpinResult
{
    public SymbolType[] symbols;

    public bool isWin;
    public int payoutMultiplier;
    public int payoutAmount;

    public SpinResult(SymbolType[] symbols)
    {
        this.symbols = symbols;
        isWin = false;
        payoutMultiplier = 0;
        payoutAmount = 0;
    }
}