using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System;

public class GameUI : MonoBehaviour
{
    [SerializeField] private Animator UIAnim;
    [SerializeField] private CanvasGroup editorUI;

    [SerializeField] private TMP_Text coinCounterText;

    [SerializeField] private GameObject winPopUp;
    [SerializeField] private TMP_Text winText;
    void Start()
    {
        coinCounterText.text = "0/" + FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;

        winText.text = $"LEVEL {GameController.GetCurrentLevelNumber()} COMPLETE";
        GameController.gameStartEvent += HideEditorUI;
        GameController.returnToDrawEvent += ShowEditorUI;
        GameController.returnToDrawEvent += ResetCoinCounter;
        GameController.coinReceivedEvent += UpdateCoinCounter;
        GameController.winEvent += ShowWinUI;
    }
    private void OnDisable()
    {
        GameController.gameStartEvent -= HideEditorUI;
        GameController.returnToDrawEvent -= ShowEditorUI;
        GameController.returnToDrawEvent -= ResetCoinCounter;
        GameController.coinReceivedEvent -= UpdateCoinCounter;
        GameController.winEvent -= ShowWinUI;
    }
    private void ShowWinUI()
    {
        editorUI.interactable = false;
        winPopUp.SetActive(true);
    }

    private void HideEditorUI()
    {
        editorUI.interactable = false;
        UIAnim.SetTrigger("HideUI");
    }
    private void ShowEditorUI()
    {
        editorUI.interactable = true;
        UIAnim.SetTrigger("ShowUI");
    }

    public void NextLvlButton() => SceneController.StartSceneTransition(GameController.GetCurrentLevelNumber() + 1);

    private void UpdateCoinCounter()
    {
        string[] textParts = coinCounterText.text.Split("/");
        coinCounterText.text = (Convert.ToInt32(textParts[0]) + 1) + "/" + textParts[1];
    }

    private void ResetCoinCounter() => coinCounterText.text = "0/" + coinCounterText.text.Split("/")[1];
}
