using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public Vector3 RotateDirection;
    public float RotateSpeed;
    void Update()
    {
        transform.Rotate(RotateDirection * Time.deltaTime * RotateSpeed);
    }
}
