using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform Target;
    public Vector3 Offset;
    private void LateUpdate()
    {
        transform.position = Target.position + Offset;
    }
}
