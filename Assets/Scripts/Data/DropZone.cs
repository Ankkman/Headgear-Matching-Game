using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public bool isOccupied = false;
    public DraggableFact currentFact;

    private FactDropMonitor dropMonitor;

    void Start()
    {
        dropMonitor = FindObjectOfType<FactDropMonitor>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (isOccupied) return;

        DraggableFact dropped = eventData.pointerDrag.GetComponent<DraggableFact>();
        if (dropped != null)
        {
            dropped.transform.SetParent(transform);

            // FIT the fact card perfectly inside the dropzone
            RectTransform droppedRT = dropped.GetComponent<RectTransform>();
            RectTransform dropZoneRT = GetComponent<RectTransform>();

            droppedRT.anchorMin = new Vector2(0, 0);
            droppedRT.anchorMax = new Vector2(1, 1);
            droppedRT.offsetMin = Vector2.zero;
            droppedRT.offsetMax = Vector2.zero;
            droppedRT.pivot = new Vector2(0.5f, 0.5f);
            droppedRT.localScale = Vector3.one;
            droppedRT.anchoredPosition = Vector2.zero;

            isOccupied = true;
            currentFact = dropped;
            dropped.isDropped = true;

            // ✅ Update selected fact
            HeadgearCardUI headgearCard = GetComponentInParent<HeadgearCardUI>();
            if (headgearCard != null)
            {
                headgearCard.SetSelectedFact(dropped.factText);
                headgearCard.HighlightAsSelected();
            }

            // ✅ Notify monitor script
            if (dropMonitor != null)
            {
                dropMonitor.RegisterDrop();
            }
        }
    }
}
