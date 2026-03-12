using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DrawManager : MonoBehaviour
{
    public float drawPoints;
    [SerializeField] private Line linePrefab;
    [SerializeField] private Slider drawPointsSlider;
    [SerializeField] private LayerMask noDrawLayer;
    private List<Line> lines = new List<Line>();
    private Line currentLine;
    private bool isDrawing;
    private bool enable;

    public const float RESOLUTION = 0.05f;

    private void Awake() => drawPointsSlider.maxValue = drawPoints;

    void Update()
    {
        drawPointsSlider.value = drawPoints;

        if (!enable)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        bool canInteract = CanDraw();

        if (isDrawing && !canInteract)
            StopDrawing();

        if (Input.GetMouseButtonDown(0) && canInteract && drawPoints > 0)
        {
            currentLine = Instantiate(linePrefab, mousePos, Quaternion.identity);
            lines.Add(currentLine);
            isDrawing = true;
        }

        if (Input.GetMouseButton(0) && isDrawing)
        {
            if (drawPoints > 0)
                drawPoints -= currentLine.SetPosition(mousePos);
            else
                StopDrawing();
        }

        if (Input.GetMouseButtonUp(0) && isDrawing)
            StopDrawing();
    }

    private void StopDrawing()
    {
        isDrawing = false;

        if (currentLine != null)
        {
            if (currentLine.lineRenderer.positionCount <= 1)
            {
                drawPoints += currentLine.drawPointsCost;

                if (lines.Contains(currentLine))
                    lines.Remove(currentLine);

                Destroy(currentLine.gameObject);
            }
            currentLine = null;
        }
    }

    public void ClearLines()
    {
        drawPoints = drawPointsSlider.maxValue;

        foreach (var line in lines)
            if(line != null)
                Destroy(line.gameObject);

        lines.Clear();
    }

    public void EnableDrawManager(bool b) => enable = b;

    private bool CanDraw()
    {
        Vector3 viewPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        bool isInsideScreen = viewPos.x >= 0 && viewPos.x <= 1 && viewPos.y >= 0 && viewPos.y <= 1;

        if (!isInsideScreen) return false;

        bool isOverUI;
        if (Input.touchCount > 0)
            isOverUI = EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        else
            isOverUI = EventSystem.current.IsPointerOverGameObject();

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hitCollider = Physics2D.OverlapPoint(mouseWorldPos, noDrawLayer);

        return isInsideScreen && !isOverUI && (hitCollider == null);
    }
}
