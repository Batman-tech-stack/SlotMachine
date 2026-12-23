
[System.Serializable]
public struct SpinResult
{
    public SymbolType reel1Symbol;
    public SymbolType reel2Symbol;
    public SymbolType reel3Symbol;

    public bool isWin;
    public int payoutMultiplier;
    public int payoutAmount;
}
