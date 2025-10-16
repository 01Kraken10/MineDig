using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PetForcePanelAnim : MonoBehaviour
{
    public AnimationCurve animationCurve;
    public float AnimationSpeed;
    public Vector3 StartScale;

    private RectTransform rectTransform;
    private Canvas canvas;
    private bool isFollowing = true;
    public Text ForceText;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    private void Update()
    {
        if (isFollowing)
        {
            transform.position = Input.mousePosition;
        }
    }

    public void Open(float Force)
    {
        isFollowing = false;
        transform.localScale = StartScale;
        ForceText.text = "X" + Force.ToString();
        Sequence animation = DOTween.Sequence();
        animation
            .Append(transform.DOScale(Vector3.one, AnimationSpeed).SetEase(animationCurve));
        
    }

    public void Close()
    {
        Sequence animation = DOTween.Sequence();
        animation
            .Append(transform.DOScale(StartScale, AnimationSpeed).SetEase(Ease.OutSine));

        isFollowing = true;
    }
}
