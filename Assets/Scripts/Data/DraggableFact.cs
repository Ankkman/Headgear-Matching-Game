using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableFact : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject placeholderPrefab;

    private Transform originalParent;
    private int originalSiblingIndex;
    private GameObject placeholder;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Canvas mainCanvas;

    public bool isDropped = false;

    public string factText;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        mainCanvas = FindObjectOfType<Canvas>();

        factText = GetComponentInChildren<TextMeshProUGUI>().text;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isDropped) return;

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();

         // Instantiate placeholder
        placeholder = Instantiate(placeholderPrefab, originalParent);
        placeholder.transform.SetSiblingIndex(originalSiblingIndex);

        // ✅ Copy the text from the dragged card into the placeholder
        
        TextMeshProUGUI placeholderText = placeholder.GetComponentInChildren<TextMeshProUGUI>();
        if (placeholderText != null)
        {
            placeholderText.text = factText; // factText is already set in Awake()
        }

        transform.SetParent(mainCanvas.transform);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDropped) return;

        rectTransform.anchoredPosition += eventData.delta / mainCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        if (transform.parent == mainCanvas.transform)
        {
            transform.SetParent(originalParent);
            transform.SetSiblingIndex(originalSiblingIndex);
            Destroy(placeholder);
        }
    }

    public void ResetDrop()
    {
        isDropped = false;
        transform.SetParent(originalParent);
        transform.SetSiblingIndex(originalSiblingIndex);
        Destroy(placeholder);
    }
}
