using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class DotweenOpenPanel : MonoBehaviour
{
    public Transform PanelChilds;
    public Image Panel;
    public float AnimSpeed;
    public Vector3 MaxScale;
    public AnimationCurve AnimCruve;
    public void Open()
    {
        PanelChilds.DOScale(MaxScale, AnimSpeed).SetEase(Ease.InQuad);
        Panel.DOFade(1f, AnimSpeed);
    }
    public void Close()
    {
        PanelChilds.DOScale(Vector3.zero, AnimSpeed).SetEase(AnimCruve);
        Panel.DOFade(0f, AnimSpeed * 2f);
    }
}
