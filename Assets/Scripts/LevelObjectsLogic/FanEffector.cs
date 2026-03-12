using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FanEffector : MonoBehaviour
{
    [SerializeField] private float minForce, maxForce;
    [SerializeField] private GameObject center;
    [SerializeField] private LayerMask defaultLayer;
    private AreaEffector2D effector;
    private BoxCollider2D effectorCol;

    private GameObject ball;
    private bool ballTouchingFanZone;

    private void Start() 
    {
        effector = GetComponent<AreaEffector2D>();
        effectorCol = GetComponent<BoxCollider2D>();
        effector.forceAngle = transform.rotation.z + 90f;
    } 

    private void Update()
    {
        if (ballTouchingFanZone && !IsWayObstructed())
            effector.forceMagnitude = Mathf.Lerp(maxForce, minForce, CalculateFanForce());
        else
            effector.forceMagnitude = 0f;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag != "Ball")
            return;

        ball = col.gameObject;
        ballTouchingFanZone = true;
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.tag != "Ball")
            return;

        ball = col.gameObject;
        ballTouchingFanZone = false;
    }

    private float CalculateFanForce() //returns normalized value of ball position between nearest and farthest point in fan effector
    {
        float dist = Vector2.Distance(center.transform.position, ball.transform.position);
        return dist / effectorCol.bounds.size.y;
    }

    private bool IsWayObstructed()
    {
        if(ball == null) return false;
        Vector2 dir = ball.transform.position - center.transform.position;
        RaycastHit2D hit = Physics2D.Raycast(center.transform.position, dir, 20f, defaultLayer);

        if(hit.collider == null) return false;

        Debug.Log(hit.collider.gameObject.name);

        return !hit.collider.gameObject.CompareTag("Ball");
    }
}
