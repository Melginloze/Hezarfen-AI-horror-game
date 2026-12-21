using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _highlightColor = Color.white;
    [SerializeField] private Image _crosshairImage;

    private void Awake()
    {
        SetHighlight(false);
    }

    public void SetHighlight(bool value)
    {
        _crosshairImage.color = value ? _highlightColor : _normalColor;
    }
}