using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetObject : MonoBehaviour
{
    public Transform Player;
    public int PetIndex;
    private void Update()
    {
        transform.LookAt(Player.position);
    }
}
