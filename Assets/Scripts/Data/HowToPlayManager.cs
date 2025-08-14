using UnityEngine;
using UnityEngine.UI;

public class HowToPlayManager : MonoBehaviour
{
    [Tooltip("Drag your 3 panel GameObjects here (order matters).")]
    public GameObject[] panels;

    [Tooltip("Next button (right arrow)")]
    public Button nextButton;

    [Tooltip("Previous button (left arrow)")]
    public Button prevButton;

    private int currentIndex = 0;

    void Start()
    {
        // Add listeners to ensure buttons work even if not wired in Inspector
        if (nextButton != null) nextButton.onClick.AddListener(NextPanel);
        if (prevButton != null) prevButton.onClick.AddListener(PrevPanel);

        // show first panel initially
        ShowPanel(0);
    }

    public void ShowPanel(int index)
    {
        if (panels == null || panels.Length == 0) return;

        currentIndex = Mathf.Clamp(index, 0, panels.Length - 1);

        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null) panels[i].SetActive(i == currentIndex);
        }

        UpdateButtons();
    }

    public void NextPanel()
    {
        if (panels == null || panels.Length == 0) return;
        if (currentIndex < panels.Length - 1)
            ShowPanel(currentIndex + 1);
    }

    public void PrevPanel()
    {
        if (panels == null || panels.Length == 0) return;
        if (currentIndex > 0)
            ShowPanel(currentIndex - 1);
    }

    private void UpdateButtons()
    {
        if (nextButton != null)
        {
            // Next visible for all pages except the last one
            nextButton.gameObject.SetActive(currentIndex < panels.Length - 1);
        }

        if (prevButton != null)
        {
            // Prev visible for all pages except the first one
            prevButton.gameObject.SetActive(currentIndex > 0);
        }
    }
}
