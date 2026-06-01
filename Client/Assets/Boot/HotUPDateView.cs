using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotUPDateView : MonoBehaviour
{
    [SerializeField] private TMP_Text _TextTips;
    [SerializeField] private Slider _slider;
    [SerializeField] private TMP_Text _TextPgrs;
    [SerializeField] private Image _imgPoint;

    private float _trackWidth;
    private bool _trackWidthCached;

    public void RefreshUI(float prgs, string prgsTex)
    {
        _slider.value = prgs;
        _TextPgrs.SetText(prgsTex);
        UpdateIconPosition(prgs);
    }

    private void CacheTrackWidth()
    {
        if (_trackWidthCached && _trackWidth > 0f)
            return;

        RectTransform trackRect = _slider.fillRect != null
            ? _slider.fillRect.parent as RectTransform
            : _slider.transform as RectTransform;

        if (trackRect == null)
            return;

        Canvas.ForceUpdateCanvases();
        _trackWidth = trackRect.rect.width;
        _trackWidthCached = _trackWidth > 0f;
    }

    private void UpdateIconPosition(float prgs)
    {
        CacheTrackWidth();
        if (_trackWidth <= 0f)
            return;

        var iconRect = _imgPoint.rectTransform;
        float y = iconRect.anchoredPosition.y;
        iconRect.anchoredPosition = new Vector3(_trackWidth * (prgs - 0.5f), y, 0f);
    }
}
