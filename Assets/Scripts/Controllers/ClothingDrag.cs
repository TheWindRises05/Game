using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClothingDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("交互反馈")]
    [SerializeField] private float dragScale = 0.95f;
    [SerializeField] private float restoreSpeed = 10f;

    [Header("回调事件")]
    public System.Action<RectTransform> OnSuccessfulDrop;

    private RectTransform rectTransform;
    private RectTransform canvasRectTransform;
    private CanvasGroup canvasGroup;
    private int originalSiblingIndex;
    private Canvas canvas;
    private Vector2 offset;
    private Vector3 originalScale;
    private Transform parentTransform;

    private GridLayoutGroup gridLayout;
    private RectTransform gridContainer;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError($"{name}: RectTransform not found!");
            return;
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning($"{name}: Canvas not found!");
        }
        else
        {
            canvasRectTransform = canvas.GetComponent<RectTransform>();
        }

        parentTransform = rectTransform.parent;
        originalScale = rectTransform.localScale;

        FindGridLayout();
    }

    private void FindGridLayout()
    {
        Transform current = parentTransform;
        while (current != null)
        {
            gridLayout = current.GetComponent<GridLayoutGroup>();
            if (gridLayout != null)
            {
                gridContainer = current.GetComponent<RectTransform>();
                break;
            }
            current = current.parent;
        }

        if (gridLayout == null)
        {
            Debug.LogWarning($"{name}: No GridLayoutGroup found in parent hierarchy");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (rectTransform == null) return;

        originalSiblingIndex = transform.GetSiblingIndex();

        SwapSiblingWithTopmostDraggable();

        transform.SetAsLastSibling();

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint);
        offset = rectTransform.anchoredPosition - localPoint;

        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        rectTransform.localScale = originalScale * dragScale;
    }

    private void SwapSiblingWithTopmostDraggable()
    {
        int myIndex = transform.GetSiblingIndex();
        Transform parent = transform.parent;
        if (parent == null) return;

        int highestDraggableIndex = -1;
        ClothingDrag highestDraggable = null;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child == transform) continue;

            ClothingDrag otherDrag = child.GetComponent<ClothingDrag>();
            if (otherDrag != null && i > highestDraggableIndex)
            {
                highestDraggableIndex = i;
                highestDraggable = otherDrag;
            }
        }

        if (highestDraggable != null)
        {
            highestDraggable.transform.SetSiblingIndex(myIndex);
            transform.SetSiblingIndex(highestDraggableIndex);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (rectTransform == null || canvasRectTransform == null) return;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint);

        Vector2 newPosition = localPoint + offset;

        rectTransform.anchoredPosition = newPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (rectTransform == null) return;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        StartCoroutine(RestoreScale());

        if (gridLayout != null)
        {
            int newGridIndex = CalculateGridIndex();
            SetGridSiblingIndex(newGridIndex);
            OnSuccessfulDrop?.Invoke(rectTransform);
        }
        else
        {
            transform.SetSiblingIndex(originalSiblingIndex);
        }
    }

    private int CalculateGridIndex()
    {
        if (gridContainer == null || gridLayout == null)
            return originalSiblingIndex;

        Vector2 itemPos = rectTransform.anchoredPosition;
        Vector2 containerPos = gridContainer.anchoredPosition;

        Vector2 relativePos = itemPos - containerPos;

        int constraintCount = gridLayout.constraintCount;
        float cellWidth = gridLayout.cellSize.x + gridLayout.spacing.x;
        float cellHeight = gridLayout.cellSize.y + gridLayout.spacing.y;

        int col = Mathf.FloorToInt((relativePos.x + cellWidth / 2) / cellWidth);
        int row = Mathf.FloorToInt((relativePos.y + cellHeight / 2) / cellHeight);

        col = Mathf.Clamp(col, 0, constraintCount - 1);
        row = Mathf.Max(row, 0);

        if (gridLayout.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
        {
            return row * constraintCount + col;
        }
        else
        {
            return row * constraintCount + col;
        }
    }

    private void SetGridSiblingIndex(int targetIndex)
    {
        Transform parent = transform.parent;
        if (parent == null) return;

        int childCount = parent.childCount;
        if (childCount <= 1) return;

        List<Transform> draggables = new List<Transform>();
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parent.GetChild(i);
            ClothingDrag drag = child.GetComponent<ClothingDrag>();
            if (drag != null)
            {
                draggables.Add(child);
            }
        }

        if (draggables.Count <= 1) return;

        draggables.Sort((a, b) =>
        {
            Vector2 posA = a.GetComponent<RectTransform>().anchoredPosition;
            Vector2 posB = b.GetComponent<RectTransform>().anchoredPosition;
            if (gridLayout != null && gridLayout.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
            {
                int rowA = Mathf.FloorToInt((posA.y + gridLayout.cellSize.y) / (gridLayout.cellSize.y + gridLayout.spacing.y));
                int rowB = Mathf.FloorToInt((posB.y + gridLayout.cellSize.y) / (gridLayout.cellSize.y + gridLayout.spacing.y));
                if (rowA != rowB) return rowA.CompareTo(rowB);
                return posA.x.CompareTo(posB.x);
            }
            return posA.y.CompareTo(posB.y);
        });

        int targetPos = Mathf.Clamp(targetIndex, 0, draggables.Count);

        Transform draggedItem = transform;
        draggables.Remove(draggedItem);

        int insertIndex = 0;
        for (int i = 0; i < draggables.Count; i++)
        {
            Vector2 siblingPos = draggables[i].GetComponent<RectTransform>().anchoredPosition;
            Vector2 myPos = draggedItem.GetComponent<RectTransform>().anchoredPosition;

            if (gridLayout != null)
            {
                float cellWidth = gridLayout.cellSize.x + gridLayout.spacing.x;
                float cellHeight = gridLayout.cellSize.y + gridLayout.spacing.y;
                int siblingCol = Mathf.FloorToInt((siblingPos.x - gridContainer.anchoredPosition.x + cellWidth / 2) / cellWidth);
                int siblingRow = Mathf.FloorToInt((siblingPos.y - gridContainer.anchoredPosition.y + cellHeight / 2) / cellHeight);
                int myCol = Mathf.FloorToInt((myPos.x - gridContainer.anchoredPosition.x + cellWidth / 2) / cellWidth);
                int myRow = Mathf.FloorToInt((myPos.y - gridContainer.anchoredPosition.y + cellHeight / 2) / cellHeight);

                if (gridLayout.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
                {
                    if (myRow < siblingRow || (myRow == siblingRow && myCol <= siblingCol))
                    {
                        insertIndex = i;
                        break;
                    }
                }
                else
                {
                    if (myCol < siblingCol || (myCol == siblingCol && myRow <= siblingRow))
                    {
                        insertIndex = i;
                        break;
                    }
                }
            }
            else
            {
                if (myPos.y > siblingPos.y || (Mathf.Abs(myPos.y - siblingPos.y) < 1 && myPos.x <= siblingPos.x))
                {
                    insertIndex = i;
                    break;
                }
            }
            insertIndex = i + 1;
        }

        draggables.Insert(insertIndex, draggedItem);

        for (int i = 0; i < draggables.Count; i++)
        {
            draggables[i].SetSiblingIndex(i);
        }
    }

    private IEnumerator RestoreScale()
    {
        while (rectTransform != null &&
            Vector3.Distance(rectTransform.localScale, originalScale) > 0.01f)
        {
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, originalScale, Time.deltaTime * restoreSpeed);
            yield return null;
        }
        if (rectTransform != null)
            rectTransform.localScale = originalScale;
    }
}