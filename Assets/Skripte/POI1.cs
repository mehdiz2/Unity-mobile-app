using UnityEngine;
using UnityEngine.InputSystem; 
public class POI1 : MonoBehaviour
{
    [Header("References")]
    public GameObject infoPanel;
    public Transform imageTarget;

    [Header("Panel Offset")]
    public Vector3 panelOffset = new Vector3(0f, 0.2f, 0f);

    private bool isVisible = false;
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
    }

    void Update()
    {
        // TOUCH (Android / iOS)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            HandleTouch(touchPos);
        }

        // EDITOR MOUSE (New Input System)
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
                ToggleInfoPanel();
            }
        }
    }

    void ToggleInfoPanel()
    {
        if (infoPanel == null) return;
        isVisible = !isVisible;
        infoPanel.SetActive(isVisible);
    }
}