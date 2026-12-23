
using UnityEngine;
using UnityEngine.UI;

public class ReelSymbol : MonoBehaviour
{
    [SerializeField] private Image symbolImage;

    public void SetSymbol(Sprite sprite)
    {
        symbolImage.sprite = sprite;
    }
}
