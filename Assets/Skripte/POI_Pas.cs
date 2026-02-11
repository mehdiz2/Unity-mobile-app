using UnityEngine;
using UnityEngine.InputSystem;

public class POI_Pas : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    [Header("Animation")]
    public Animator dogAnimator;

    private bool isVisible = false;
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
    }

    void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleTouch(Touchscreen.current.primaryTouch.position.ReadValue());
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleTouch(Mouse.current.position.ReadValue());
        }
    }

    void HandleTouch(Vector2 screenPosition)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform)
            {
                TogglePOI();
            }
        }
    }

    void TogglePOI()
    {
        isVisible = !isVisible;
        if (infoPanel != null) infoPanel.SetActive(isVisible);
        if (dogAnimator != null)
        {
            if (isVisible)
            {
                // pusti animaciju
                dogAnimator.SetTrigger("PlayAction");
            }
            else
            {
                // vrati u idle (standing)
                dogAnimator.Play("standing");
            }
        }
    }
}