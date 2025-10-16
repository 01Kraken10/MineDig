using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeleportCooldown : MonoBehaviour
{
    public float[] TeleportTimers;
    public Text[] TimersTexts;
    public GameObject[] TimersParents;
    public float MainCooldown;
    private void Update() {
        for (int i = 0; i < TeleportTimers.Length; i++)
        {
            if (TeleportTimers[i] > 0)
            {
                TeleportTimers[i] -= Time.deltaTime;
            }
            TimersTexts[i].text = Mathf.RoundToInt(TeleportTimers[i]).ToString();
            if (TeleportTimers[i] <= 0)
            {
                TimersParents[i].SetActive(false);
            }
        }
    }
    public void StartCooldown(int TeleportIndex)
    {
        TimersParents[TeleportIndex].SetActive(true);
        TeleportTimers[TeleportIndex] = MainCooldown;
    }
}
