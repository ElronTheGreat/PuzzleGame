using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstrumentManager : MonoBehaviour
{
    [SerializeField] private CameraScroller scroller;
    [SerializeField] private DrawManager drawManager;
    [SerializeField] private GameObject eraser;

    private void Start() => GameController.gameStartEvent += SwitchToScroller;
    private void OnDisable() => GameController.gameStartEvent -= SwitchToScroller;
    
    public void SwitchToScroller()
    {
        scroller.enabled = true;
        drawManager.EnableDrawManager(false);
        eraser.SetActive(false);
    }
    public void SwitchToDraw()
    {
        scroller.enabled = false;
        drawManager.EnableDrawManager(true);
        eraser.SetActive(false);
    }
    public void SwitchToEraser()
    {
        scroller.enabled = false;
        drawManager.EnableDrawManager(false);
        eraser.SetActive(true);
    }
}
