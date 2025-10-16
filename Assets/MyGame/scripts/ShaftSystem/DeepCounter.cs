using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeepCounter : MonoBehaviour
{
    public float MaxDeep = -25f;               // Минимальная глубина игрока (отрицательное число)
    public float MinDeep = 0f;                 // Максимальная (поверхность)
    public float LocatorMinX = 220f;           // X, когда игрок на поверхности
    public float LocatorMaxX = -220f;          // X, когда игрок на максимальной глубине
    public RectTransform PlayerLocator;
    public Transform Player;
    public Text DeepText;
    private void Update()
    {
        float t = Mathf.InverseLerp(MinDeep, MaxDeep, Player.position.y); // нормализуем
        float locatorX = Mathf.Lerp(LocatorMinX, LocatorMaxX, t);          // интерполируем
        PlayerLocator.localPosition = new Vector3(locatorX, 0f, 0f);
        DeepText.text = Mathf.Round(Player.position.y).ToString();
    }
}
