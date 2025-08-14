using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public GameObject headgearCardPrefab;
    public GameObject factCardPrefab;
    public Transform headgearContainer; // Left panel
    public Transform factContainer;     // Right panel

    private HeadgearDatabase db;

    void Start()
    {
        db = FindObjectOfType<HeadgearDatabase>();
        GenerateUI();
    }

    void GenerateUI()
    {
        foreach (HeadgearFact fact in db.selectedQuestions)
        {
            GameObject card = Instantiate(headgearCardPrefab, headgearContainer);
            card.GetComponent<HeadgearCardUI>().SetData(fact);
        }

       foreach (string factText in db.shuffledFacts)
        {
            GameObject factCard = Instantiate(factCardPrefab, factContainer);

            // ✅ Set visible text
            factCard.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = factText;

            // ✅ Set internal data
            DraggableFact factScript = factCard.GetComponent<DraggableFact>();
            if (factScript != null)
            {
                factScript.factText = factText;
            }
        }

    }
}
