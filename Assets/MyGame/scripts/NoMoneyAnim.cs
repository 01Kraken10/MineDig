using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NoMoneyAnim : MonoBehaviour
{
    public RectTransform AnimatedObject;
    public float AnimSpeed;
    public void SendMessage()
    {
        AnimatedObject.DOScale(Vector3.one, AnimSpeed);
        Sequence animation = DOTween.Sequence();
        animation
            .Append(AnimatedObject.DOScale(Vector3.one, AnimSpeed))
            .Append(AnimatedObject.DORotate(new Vector3(0, 0, 15), 0.3f))
            .Append(AnimatedObject.DORotate(new Vector3(0, 0, -15), 0.3f));
        animation.OnComplete(() => 
        {
            AnimatedObject.DORotate(Vector3.zero, 0.2f)
            .OnComplete(() =>
            {
                AnimatedObject.DOScale(Vector3.zero, AnimSpeed);
            });
        });
    }
}
