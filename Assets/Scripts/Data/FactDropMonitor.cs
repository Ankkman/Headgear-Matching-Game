using UnityEngine;
using UnityEngine.UI;

public class FactDropMonitor : MonoBehaviour
{
    public Button checkScoreButton;
    public int totalDropZones = 5;

    private int currentDropCount = 0;

    void Start()
    {
        checkScoreButton.gameObject.SetActive(false);
    }

    public void RegisterDrop()
    {
        currentDropCount++;

        if (currentDropCount >= totalDropZones)
        {
            checkScoreButton.gameObject.SetActive(true);
        }
    }

    public void ResetDropCount()
    {
        currentDropCount = 0;
        checkScoreButton.gameObject.SetActive(false);
    }
}
