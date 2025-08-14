using UnityEngine;
using System.Collections.Generic;

public class HeadgearDatabase : MonoBehaviour
{
    public HeadgearFactList headgearFactList;

    // Final 5 to be used in game
    public List<HeadgearFact> selectedQuestions = new List<HeadgearFact>();
    public List<string> shuffledFacts = new List<string>();

    void Awake()
    {
        LoadDatabase();
        SelectRandomQuestions();
    }

    void LoadDatabase()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("Data/headgear_facts");

        if (jsonFile != null)
        {
            headgearFactList = JsonUtility.FromJson<HeadgearFactList>("{\"headgearList\":" + jsonFile.text + "}");
            Debug.Log("Database loaded. Total entries: " + headgearFactList.headgearList.Length);
        }
        else
        {
            Debug.LogError("headgear_facts.json not found in Resources/Data/");
        }
    }

    void SelectRandomQuestions()
    {
        selectedQuestions.Clear();
        shuffledFacts.Clear();

        List<HeadgearFact> tempList = new List<HeadgearFact>(headgearFactList.headgearList);

        // Shuffle full list
        for (int i = 0; i < tempList.Count; i++)
        {
            HeadgearFact temp = tempList[i];
            int rand = Random.Range(i, tempList.Count);
            tempList[i] = tempList[rand];
            tempList[rand] = temp;
        }

        // Pick first 5 from shuffled list
        for (int i = 0; i < 5; i++)
        {
            selectedQuestions.Add(tempList[i]);
            shuffledFacts.Add(tempList[i].fact);
        }

        // Shuffle only facts
        for (int i = 0; i < shuffledFacts.Count; i++)
        {
            string temp = shuffledFacts[i];
            int rand = Random.Range(i, shuffledFacts.Count);
            shuffledFacts[i] = shuffledFacts[rand];
            shuffledFacts[rand] = temp;
        }

        Debug.Log("Selected 5 random questions and shuffled facts.");
    }
}
