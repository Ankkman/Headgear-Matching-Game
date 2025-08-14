using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneController : MonoBehaviour
{
    public void CheckAnswersAndShowResults()
    {
        HeadgearCardUI[] cards = FindObjectsOfType<HeadgearCardUI>();
        List<HeadgearResult> results = new List<HeadgearResult>();

        foreach (var card in cards)
        {
            string selectedFact = card.GetSelectedFact();
            string correctFact = card.GetCorrectFact();

            HeadgearResult result = new HeadgearResult
            {
                headgearName = card.titleText.text,
                imagePath = "Images/" + card.headgearImage.sprite.name,
                selectedFact = selectedFact,
                correctFact = correctFact
            };

            Debug.Log($"Storing Result - {result.headgearName} | Selected: {selectedFact} | Correct: {correctFact} | IsCorrect: {result.IsCorrect}");

            results.Add(result);
        }

        GameResultData.Results = results;
        SceneManager.LoadScene("Result");
    }
}
