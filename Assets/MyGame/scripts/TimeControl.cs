using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeControl : MonoBehaviour
{
    public void Freeze()
    {
        FullscreenAdd.IsAd = true;
        AudioListener.volume = 0;
        Time.timeScale = 0;
    }
    public void UnFreeze()
    {
        Time.timeScale = 1;
        FullscreenAdd.IsAd = false;
    }
}
