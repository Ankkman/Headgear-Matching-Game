using UnityEngine;
using TMPro;

public class ResultController : MonoBehaviour
{
    public Transform contentParent;            
    public GameObject resultCardPrefab;   

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
     

    void Start()
    {
        Debug.Log("Loading results... Count: " + GameResultData.Results.Count);
        LoadResults();
    }

   void LoadResults()
    {
        if (GameResultData.Results == null || GameResultData.Results.Count == 0)
        {
            Debug.LogWarning("No results found. Did you forget to set GameResultData.Results?");
            return;
        }

        int correctCount = 0;
        int total = GameResultData.Results.Count;

        foreach (var data in GameResultData.Results)
        {
            Debug.Log($"Creating card for: {data.headgearName} | Selected: {data.selectedFact} | Correct: {data.correctFact}");

            GameObject cardObj = Instantiate(resultCardPrefab, contentParent);
            ResultCard card = cardObj.GetComponent<ResultCard>();

            if (card != null)
            {
                Sprite headgearSprite = Resources.Load<Sprite>(data.imagePath);
                if (headgearSprite == null)
                {
                    Debug.LogWarning("Could not load sprite at: " + data.imagePath);
                }

                card.Setup(
                    headgearSprite,
                    data.headgearName,
                    data.selectedFact,
                    data.correctFact,
                    data.IsCorrect
                );
            }

            // ✅ Count correct answers
            if (data.IsCorrect)
                correctCount++;
        }

        // ✅ Show score text
        if (scoreText != null)
        {
            scoreText.text = $"You got {correctCount} out of {total} correct!";
        }

        // ✅ Show feedback message
        if (feedbackText != null)
        {
            if (correctCount == total)
            {
                feedbackText.text = "🎉 Congratulations!\nYou’re a headgear hero!";
            }
            else
            {
                feedbackText.text = "Good try! Tap RETRY to improve your score.";
            }
        }
    }

}
