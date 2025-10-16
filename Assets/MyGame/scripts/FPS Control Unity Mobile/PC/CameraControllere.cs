using UnityEngine;

public class CameraControllere : MonoBehaviour
{
    public float sensitivity;
    public Transform PlayerBody;
    float xRotation;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.None;
        }
        float MouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float MouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        xRotation -= MouseY;
        xRotation = Mathf.Clamp(xRotation, -89f, 89f);
        
        if(Cursor.lockState == CursorLockMode.Locked)
        {
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f).normalized;
            PlayerBody.Rotate(Vector3.up * MouseX);
        }
    }
    public void LockCursor()
    {
        if(!ComputerOpen.IsPanelOpen && !SettingsControllere.IsMobile)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
