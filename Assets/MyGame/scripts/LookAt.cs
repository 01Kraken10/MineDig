using UnityEngine;

public class LookAt : MonoBehaviour
{
    public Transform Target;
    public bool rotateX = false;
    public bool rotateY = true;
    public bool rotateZ = false;

    public float OffsetX;
    public float OffsetY;
    public float OffsetZ;
    void Update()
    {
        if (Target == null) return;

        Vector3 direction = Target.position - transform.position;
        Vector3 euler = Quaternion.LookRotation(direction).eulerAngles;

        Vector3 currentEuler = transform.rotation.eulerAngles;

        float x = rotateX ? euler.x + OffsetX : currentEuler.x;
        float y = rotateY ? euler.y + OffsetY : currentEuler.y;
        float z = rotateZ ? euler.z + OffsetZ : currentEuler.z;

        transform.rotation = Quaternion.Euler(x, y, z);
    }
}
