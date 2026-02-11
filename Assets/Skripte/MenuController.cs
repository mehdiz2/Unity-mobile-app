using System.Collections;
using UnityEngine;
public class MenuController : MonoBehaviour
{
    public GameObject menu;
    public GameObject arCamera;
    public GameObject imageTarget;
    public GameObject arCanvas;
    public GameObject helpPanel;
    [Header("UI")]
    public GameObject quitButton;   
    [Header("Audio")]
    public AudioSource menuMusic;
    private bool helpOpenedFromAR = false;

    [Header("POI Panels")]
    public GameObject[] poiInfoPanels;

    private void SetQuitButton(bool visible)
    {
        if (quitButton != null)
            quitButton.SetActive(visible);
    }

    void Start()
    {
        SetQuitButton(true);

        if (menuMusic != null)
            StartCoroutine(FadeInMenuMusic(1f)); // 1 sekunda fade-in
    }


    public void StartAR()
    {
        if (menu != null)
            menu.SetActive(false);

        SetQuitButton(false); // ❌ X nestaje

        if (arCamera != null)
            arCamera.SetActive(true);

        if (imageTarget != null)
            imageTarget.SetActive(true);

        if (arCanvas != null)
            arCanvas.SetActive(true);

                    // Stop menu music
        if (menuMusic != null && menuMusic.isPlaying)
            menuMusic.Stop();
    }


    public void ExitAR()
    {
        if (poiInfoPanels != null)
        {
            foreach (GameObject panel in poiInfoPanels)
                if (panel != null) panel.SetActive(false);
        }

        if (arCamera != null)
            arCamera.SetActive(false);

        if (imageTarget != null)
            imageTarget.SetActive(false);

        if (arCanvas != null)
            arCanvas.SetActive(false);

        if (menu != null)
            menu.SetActive(true);

        SetQuitButton(true); // ✅ X se vraća

                // Fade-in muzika
        if (menuMusic != null)
            StartCoroutine(FadeInMenuMusic(1f));
    }


    public void OpenHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(true);

        SetQuitButton(false); // ❌ X nestaje

        if (arCanvas != null && arCanvas.activeSelf)
        {
            arCanvas.SetActive(false);
            helpOpenedFromAR = true;
        }
        else
        {
            helpOpenedFromAR = false;
        }
    }


    public void CloseHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(false);

        if (helpOpenedFromAR && arCanvas != null)
        {
            arCanvas.SetActive(true);
            helpOpenedFromAR = false;
        }
        else
        {
            // Znači: u meniju smo
            SetQuitButton(true);
        }
    }



    public GameObject targetImagePanel;

    public void OpenTargetImage()
    {
        if (targetImagePanel != null)
            targetImagePanel.SetActive(true);

        SetQuitButton(false); // ❌ X nestaje
    }


    public void CloseTargetImage()
    {
        if (targetImagePanel != null)
            targetImagePanel.SetActive(false);

        SetQuitButton(true); // ✅ X se vraća
    }


    public void QuitApp()
    {
        Debug.Log("Aplikacija se zatvara...");
        Application.Quit();

        // Ako testiraš u editoru, Unity se ne zatvara pa možeš dodati ovo:
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }

    IEnumerator FadeInMenuMusic(float duration)
    {
        if (menuMusic == null) yield break;

        menuMusic.volume = 0f;
        menuMusic.Play();

        float targetVolume = 0.3f; // ili koliko želiš
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            menuMusic.volume = Mathf.Lerp(0f, targetVolume, t / duration);
            yield return null;
        }

        menuMusic.volume = targetVolume;
    }
}