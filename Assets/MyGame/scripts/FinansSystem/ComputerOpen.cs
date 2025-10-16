using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ComputerOpen : MonoBehaviour
{
    public GameObject[] ClosingUI;
    public DotweenOpenPanel dotweenOpenPanel;
    public AudioSource PopupSound;
    public static bool IsPanelOpen;
    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Player")
        {
            Open();
        }
    }
    public void Open()
    {
        CycleAdd.TimeMultiply = 0; 
        Cursor.lockState = CursorLockMode.None;
        IsPanelOpen = true;
        dotweenOpenPanel.Open();
        for(int i = 0; i < ClosingUI.Length; i+=1)
        {
            ClosingUI[i].SetActive(false);
        }
        PopupSound.pitch = 1f;
        PopupSound.Play();
    }
    public void Close()
    {
        CycleAdd.TimeMultiply = 1;
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        for(int i = 0; i < ClosingUI.Length; i+=1)
        {
            ClosingUI[i].SetActive(true);
        }
        PopupSound.pitch = 0.5f;
        PopupSound.Play();
        dotweenOpenPanel.Close();
        IsPanelOpen = false;
        if(IsPanelOpen && !SettingsControllere.IsMobile)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
