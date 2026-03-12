using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraScroller : MonoBehaviour
{
    public float speed;
    public float upBorder;
    public float downBorder;

    private float upPosBorder;
    private float downPosBorder;

    private Vector2 startPos;
    private float targetPos;
    private bool inDragging = false;

    private Camera currentCamera;

    private void Start() 
    {
        currentCamera = Camera.main;

        upPosBorder = upBorder - currentCamera.orthographicSize;
        downPosBorder = downBorder + currentCamera.orthographicSize;

        transform.position = new Vector3(0f, upPosBorder, -10f); 
        targetPos = transform.position.y;
    }
    
    private void Update()
    {
        upPosBorder = upBorder - currentCamera.orthographicSize;
        downPosBorder = downBorder + currentCamera.orthographicSize;

        if (Input.GetMouseButtonDown(0) && !IsOverUI())
        {
            inDragging = true;
            startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0) && inDragging)
        {
            float delta = Camera.main.ScreenToWorldPoint(Input.mousePosition).y - startPos.y;
            targetPos = Mathf.Clamp(transform.position.y - delta, downPosBorder, upPosBorder);
        }

        if (Input.GetMouseButtonUp(0)) inDragging = false;

        transform.position = new Vector3(0f, Mathf.Lerp(transform.position.y, targetPos, speed * Time.deltaTime), -10f);
    }

    private bool IsOverUI()
    {
        bool isOverUI;
        if (Input.touchCount > 0)
            isOverUI = EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        else
            isOverUI = EventSystem.current.IsPointerOverGameObject();

        return isOverUI;
    }
}
