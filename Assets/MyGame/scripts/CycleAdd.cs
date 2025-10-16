using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class CycleAdd : MonoBehaviour
{
    public GameObject AdPanel;
    public float AdTime;
    float timer;
    public float TimeSlider;
    public static float TimeMultiply = 1;
    private void Start() {
        timer = Time.time + AdTime;
        TimeMultiply = 1;
    }
    void Update()
    {
        TimeSlider += Time.deltaTime * TimeMultiply;
        if (TimeSlider >= timer)
        {
            AdPanel.SetActive(true);
            timer = TimeSlider + AdTime;
        }
    }
}
