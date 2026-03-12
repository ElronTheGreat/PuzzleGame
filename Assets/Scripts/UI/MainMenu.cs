using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject startButton;
    [SerializeField] private float scaleTo = 1.1f;
    [SerializeField] private float duration = 1f;

    void Start()
    {
        startButton.transform.DOScale(scaleTo, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    private void OnDestroy() => transform.DOKill();

    public void ExitButton() 
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #else
		    Application.Quit();
        #endif
    }
}
