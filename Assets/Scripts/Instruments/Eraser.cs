using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eraser : MonoBehaviour
{
    [SerializeField] private DrawManager drawManager;
    private CircleCollider2D col;

    private void Start() => col = GetComponent<CircleCollider2D>();

    private void Update()
    {
        bool isInput = Input.GetMouseButton(0);
        col.enabled = isInput;

        if (isInput)
        {
            Vector3 mPos = Input.mousePosition;
            mPos.z = 10f;
            transform.position = Camera.main.ScreenToWorldPoint(mPos);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag == "LineCollider")
        {
            Line line = col.gameObject.GetComponentInParent<Line>();
            drawManager.drawPoints += line.drawPointsCost;
            Destroy(line.gameObject);
        }
    }
}
