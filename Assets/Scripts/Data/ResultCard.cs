using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultCard : MonoBehaviour
{
    public Image headgearImage;
    public TextMeshProUGUI headgearNameText;
    public TextMeshProUGUI selectedFactText;
    public TextMeshProUGUI correctFactText;   // ✅ NEW: Text for showing the correct answer
    public Image resultIcon;

    public Sprite correctIcon;
    public Sprite incorrectIcon;
    public Image backgroundPanel; // ✅ Assign this in Inspector to the card's main panel

    public void Setup(Sprite headgearSprite, string headgearName, string selectedFact, string correctFact, bool isCorrect)
    {
        Debug.Log($"Setting up card: {headgearName}, Selected: {selectedFact}, Correct: {correctFact}, IsCorrect: {isCorrect}");

        headgearImage.sprite = headgearSprite;
        headgearNameText.text = headgearName;
        selectedFactText.text = "Your Answer: " + selectedFact;
        correctFactText.text = "Correct Answer: " + correctFact;
        resultIcon.sprite = isCorrect ? correctIcon : incorrectIcon;

        // ✅ Set background color
        if (backgroundPanel != null)
        {
            if (isCorrect)
                backgroundPanel.color = new Color32(226, 255, 227, 255); // light green
            else
                backgroundPanel.color = new Color32(255, 226, 226, 255); // light red
        }
    }

}
