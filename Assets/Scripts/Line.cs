using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{
    public LineRenderer lineRenderer;
    [SerializeField] private EdgeCollider2D lineCollider;
    public float drawPointsCost;

    private readonly List<Vector2> points = new List<Vector2>();

    private void Start() => lineCollider.transform.position -= transform.position;

    public float SetPosition(Vector2 pos)
    {
        float dist = CanAppened(pos);
        drawPointsCost += dist;

        if (dist <= 0 && lineRenderer.positionCount != 0) return 0;

        points.Add(pos);

        lineRenderer.positionCount++;
        lineRenderer.SetPosition(lineRenderer.positionCount-1,pos);
        lineCollider.points = points.ToArray();

        return dist;
    }

    private float CanAppened(Vector2 pos)
    {
        if(lineRenderer.positionCount == 0) return 0f;

        float dist = Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), pos);
        return dist > DrawManager.RESOLUTION ? dist : 0;
    }
}
