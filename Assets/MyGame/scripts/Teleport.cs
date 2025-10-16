using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform[] TpPoints;
    public Transform Player;
    public void Teleporting(int TpIndex)
    {
        Player.GetComponent<CharacterController>().enabled = false;
        Player.position = TpPoints[TpIndex].position;
        Player.GetComponent<CharacterController>().enabled = true;
    }
}
