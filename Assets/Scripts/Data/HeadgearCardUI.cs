// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;

// public class HeadgearCardUI : MonoBehaviour
// {
//     public Image headgearImage;
//     public TextMeshProUGUI titleText;
//     public Transform dropZone;

//     public void SetData(HeadgearFact data)
//     {
//         titleText.text = data.name;
//         headgearImage.sprite = Resources.Load<Sprite>(data.imagePath);
//     }
// }


using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeadgearCardUI : MonoBehaviour
{
    public Image headgearImage;
    public TextMeshProUGUI titleText;
    public Transform dropZone;

    public string correctFact;  // Add this
    public string selectedFact; // Add this

    public Image backgroundImage;

    public void SetData(HeadgearFact data)
    {
        titleText.text = data.name;
        headgearImage.sprite = Resources.Load<Sprite>(data.imagePath);
        correctFact = data.fact; // Store correct fact here
    }

    

    public void SetSelectedFact(string fact)
    {
        selectedFact = fact;
    }

    public string GetSelectedFact()
    {
        return selectedFact;
    }

    public string GetCorrectFact()
    {
        return correctFact;
    }

    public void HighlightAsSelected()
    {
        if (backgroundImage != null)
        {
            backgroundImage.color = new Color32(173, 216, 230, 255); // Light blue (RGB: 173,216,230)
        }
    }
}
