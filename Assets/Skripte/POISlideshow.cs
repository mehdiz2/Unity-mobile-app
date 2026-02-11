using System;
using UnityEngine; 
using UnityEngine.UI;

public class POISlideshow : MonoBehaviour
{
    [Header("References")]
    public Image imageDisplay; // UI Image
    public Sprite[] slides; // slike proizvoda
    public GameObject panel; // panel koji uključujemo/isključujemo

    private int currentIndex = 0;

    void Start()
    {
        if (panel != null) panel.SetActive(false); // panel je skriven dok se ne klikne POI
    }

    public void ShowPanel()
    {
        if (panel != null)
        {
            panel.SetActive(true);
            UpdateImage();
        }
    }

    public void HidePanel()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void NextSlide()
    {
        if (slides.Length == 0) return;
        currentIndex = (currentIndex + 1) % slides.Length;
        UpdateImage();
    }

    public void PrevSlide()
    {
        if (slides.Length == 0) return;
        currentIndex = (currentIndex - 1 + slides.Length) % slides.Length;
        UpdateImage();
    }

    private void UpdateImage()
    {
        if (imageDisplay != null && slides.Length > 0)
            imageDisplay.sprite = slides[currentIndex];
    }

    public void TogglePanel()
    {
        if (panel == null) return;
        bool isActive = panel.activeSelf; // provjeri da li je trenutno aktivan panel
        panel.SetActive(!isActive); // obrni stanje
        if (!isActive)
        {
            currentIndex = 0; // resetuj na prvu sliku kada se otvori
            UpdateImage();
        }
    }
}