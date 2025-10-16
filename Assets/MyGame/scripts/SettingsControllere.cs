using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using YG;

public class SettingsControllere : MonoBehaviour
{
    public string deviceStr;
    public CharacterControl MobileControl;
    public float MaxMobileSensitivity;
    public CameraControllere DesctopCamera;
    public float MaxDesctopSensitivity;
    public Slider SoundsSlider;
    public Slider SensitivitySlider;
    [Header("ChangeControl")]
    public static bool IsMobile = true;
    public GameObject MobileCheck, DesctopCheck, MoveUI;
    public PlayerMovement DesctopContol;
    private void Start() {
        IsMobile = true;
        deviceStr = YandexGame.EnvironmentData.deviceType;
        if (deviceStr == "desktop")
        {
            MobileCheck.SetActive(false);
            DesctopCheck.SetActive(true);
            MoveUI.SetActive(false);
            MobileControl.enabled = false;
            DesctopContol.enabled = true;
            DesctopCamera.enabled = true;
            IsMobile = false;
        }
        else if (deviceStr == "mobile")
        {
            MobileCheck.SetActive(true);
            DesctopCheck.SetActive(false);
            MoveUI.SetActive(true);
            DesctopContol.enabled = false;
            MobileControl.enabled = true;
            DesctopCamera.enabled = false;
            IsMobile = true;
        }
    }
    void Update()
    {
        if(!FullscreenAdd.IsAd)
        {
            AudioListener.volume = SoundsSlider.value;
        }
        MobileControl.lookSpeed = SensitivitySlider.value * MaxMobileSensitivity;
        DesctopCamera.sensitivity = SensitivitySlider.value * MaxDesctopSensitivity;
    }
    public void ChangeControll()
    {
        if(IsMobile)
        {
            MobileCheck.SetActive(false);
            DesctopCheck.SetActive(true);
            MoveUI.SetActive(false);
            MobileControl.enabled = false;
            DesctopContol.enabled = true;
            DesctopCamera.enabled = true;
            IsMobile = false;
        }
        else
        {
            MobileCheck.SetActive(true);
            DesctopCheck.SetActive(false);
            MoveUI.SetActive(true);
            DesctopContol.enabled = false;
            MobileControl.enabled = true;
            DesctopCamera.enabled = false;
            IsMobile = true;
        }
    }
}
