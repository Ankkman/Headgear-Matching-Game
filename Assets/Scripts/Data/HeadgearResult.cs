using UnityEngine;

[System.Serializable]
public class HeadgearResult
{
    public string headgearName;
    public string imagePath;
    public string selectedFact;
    public string correctFact;

    // Read-only property, automatically calculated
    public bool IsCorrect => 
        string.Equals(selectedFact?.Trim(), correctFact?.Trim(), System.StringComparison.OrdinalIgnoreCase);
}
