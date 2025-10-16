using YG;
using UnityEngine;

public class FullscreenAdd : MonoBehaviour
{
    public YandexGame yandexGame;
    public static bool IsAd = false;
    public void Ad()
    {
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        yandexGame._FullscreenShow();
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }
}
