using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaftZone : MonoBehaviour
{
    public int ShaftIndex;
    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Player")
        {
            other.GetComponent<RederingZone>().SetShaft(ShaftIndex);
        }
    }
}
