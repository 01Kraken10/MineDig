using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CanvasSize : MonoBehaviour
{
    public RectTransform MainCanvas;
    public void LateUpdate()
    {
        //transform.localScale = new Vector3(MainCanvas.sizeDelta.y / 1080, MainCanvas.sizeDelta.y / 1080, 1);
        if (transform.localScale.x < 1920)
        {
            transform.localScale = new Vector3(MainCanvas.sizeDelta.x / 1920, MainCanvas.sizeDelta.x / 1920, 1);
        }
        if (MainCanvas.sizeDelta.y < 1080)
        {
            transform.localScale = new Vector3(MainCanvas.sizeDelta.y / 1080, MainCanvas.sizeDelta.y / 1080, 1);
        }
    }
}
