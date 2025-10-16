using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlinghtChange : MonoBehaviour
{
    public float current, ChangeSpeed, ShaftFlashlightForce;
    public static float Target = 35;
    public Light flashlight;
    void Update()
    {
        current = Mathf.Lerp(current, Target, Time.deltaTime * ChangeSpeed);
        flashlight.intensity = current;
    }
    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Player")
        {
            Target = ShaftFlashlightForce;
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.tag == "Player")
        {
            Target = 35f;
        }
    }
}
