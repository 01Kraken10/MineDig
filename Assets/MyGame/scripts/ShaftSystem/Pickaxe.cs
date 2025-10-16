using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Pickaxe : MonoBehaviour
{
    public float PickaxeForce, PickaxeLength;
    public Animator PickaxeAnim;
    public Transform CameraTransform, PickaxeTransform;
    public Vector3[] PickaxePositions;
    public float AnimSpeed;
    public float ClickCooldown = 0.5f; // время между ударами
    private float clickTimer = 0f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !SettingsControllere.IsMobile && !ComputerOpen.IsPanelOpen && Cursor.lockState == CursorLockMode.Locked)
        {
            Hit();
        }

        if (clickTimer > 0f)
        {
            clickTimer -= Time.deltaTime;
        }
    }

    public void Hit()
    {
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        if (clickTimer > 0f) return; // отмена, если еще не прошло время

        Ray ray = new Ray(CameraTransform.position, CameraTransform.forward);
        Debug.DrawRay(ray.origin, ray.direction, Color.red);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject.GetComponent<OreBlock>() && hit.distance <= PickaxeLength && InventoryManager.CanMine)
            {
                if (hit.collider.gameObject.GetComponent<OreBlock>().CurrentHP > 0)
                {
                    clickTimer = ClickCooldown; // запускаем кулдаун

                    Sequence animation = DOTween.Sequence();
                    animation
                        .Append(transform.DOLocalRotate(PickaxePositions[0], AnimSpeed * 1.5f))
                        .Append(transform.DOLocalRotate(PickaxePositions[1], AnimSpeed))
                        .OnComplete(() =>
                        {
                            hit.collider.gameObject.GetComponent<OreBlock>().TakeDamage(PickaxeForce);
                            transform.DOLocalRotate(Vector3.zero, AnimSpeed * 1.5f);
                        });
                }
            }
        }
    }
}
