using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.Video;

public class POI_Video : MonoBehaviour
{
    [Header("UI")]
    public GameObject videoPanel;   // Canvas ili Panel koji sadrži RawImage

    [Header("Video")]
    public VideoPlayer videoPlayer;

    private bool isPlaying = false;
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;

        if (videoPanel != null)
            videoPanel.SetActive(false);

        if (videoPlayer != null)
            videoPlayer.loopPointReached += OnVideoFinished;
    }

    void Update()
    {
        // TOUCH (mobitel)
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleTouch(Touchscreen.current.primaryTouch.position.ReadValue());
        }

        // MOUSE (editor)
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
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
                ToggleVideo();
            }
        }
    }

    void ToggleVideo()
    {
        isPlaying = !isPlaying;

        if (isPlaying)
        {
            if (videoPanel != null)
                videoPanel.SetActive(true);

            if (videoPlayer != null)
            {
                videoPlayer.Stop();
                videoPlayer.Play();
            }
        }
        else
        {
            StopAndHideVideo();
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        StopAndHideVideo();
    }

    void StopAndHideVideo()
    {
        isPlaying = false;

        if (videoPlayer != null)
            videoPlayer.Stop();

        if (videoPanel != null)
            videoPanel.SetActive(false);
    }
}