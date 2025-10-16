using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarFollower : MonoBehaviour
{
    public Image TargetBar, ThisBar;
    public float FollowSpeed = 5f;
    private void Update()
    {
        if (ThisBar.fillAmount != TargetBar.fillAmount)
        {
            ThisBar.fillAmount = Mathf.Lerp(ThisBar.fillAmount, TargetBar.fillAmount, Time.deltaTime * FollowSpeed);
        }
    }
}
