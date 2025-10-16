using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetUI : MonoBehaviour
{
    public GameObject ChoosedUI;
    public bool IsEquiped;
    public float PetForce;
    public int PetIndex;
    public void ChangeState()
    {
        if (ChoosedUI.activeSelf)
        {
            ChoosedUI.SetActive(false);
            IsEquiped = false;
        }
        else
        {
            ChoosedUI.SetActive(true);
            IsEquiped = true;
        }
    }
}
