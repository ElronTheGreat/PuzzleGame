using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BallHolder : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private GameObject currentBall;
    [SerializeField] private GameObject destroyParticle;

    public static event Action BallTouchedCoinEvent;

    private Vector2 startPos;
    private CircleCollider2D col;
    private Rigidbody2D rb;

    private void Start()
    {
        startPos = currentBall.transform.position;

        currentBall.GetComponent<Ball>().holder = this;
        col = currentBall.GetComponent<CircleCollider2D>();
        rb = currentBall.GetComponent<Rigidbody2D>();

        GameController.gameStartEvent += StartFalling;
        GameController.returnToDrawEvent += ResetBall;
    }

    private void OnDisable()
    {
        GameController.gameStartEvent -= StartFalling;
        GameController.returnToDrawEvent -= ResetBall;
    }

    private void StartFalling()
    {
        col.enabled = true;
        rb.gravityScale = 1f;
    }

    private void ResetBall()
    {
        if (currentBall.gameObject != null)
            Destroy(currentBall);
        
        currentBall = Instantiate(ballPrefab, startPos, Quaternion.identity);
        currentBall.GetComponent<Ball>().holder = this;
        col = currentBall.GetComponent<CircleCollider2D>();
        rb = currentBall.GetComponent<Rigidbody2D>();
    }

    public void StartLoseDelay()
    {
        Instantiate(destroyParticle, currentBall.transform.position, Quaternion.identity);
        Destroy(currentBall.gameObject);

        GameController.onBallDestroyEvent.Invoke();
    }
}
