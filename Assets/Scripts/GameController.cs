using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class GameController : MonoBehaviour
{
    public static Action gameStartEvent;
    public static Action returnToDrawEvent;
    public static Action coinReceivedEvent;
    public static Action onBallDestroyEvent;
    public static Action winEvent;

    [SerializeField] private int exitSceneIndex = 0;
    public static bool inGame = false;

    private int coinToWin;
    private int currentCoin;
    private Coin[] allCoins;

    private void Start()
    {
        gameStartEvent += EnterGameMode;
        returnToDrawEvent += ExitGameMode;
        returnToDrawEvent += ResetCoins;
        coinReceivedEvent += CoinReceived;
        onBallDestroyEvent += Lose;

        allCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        coinToWin = allCoins.Length;
    }

    private void OnDisable()
    {
        gameStartEvent -= EnterGameMode;
        returnToDrawEvent -= ExitGameMode;
        returnToDrawEvent -= ResetCoins;
        coinReceivedEvent -= CoinReceived;
        onBallDestroyEvent -= Lose;
    }

    public void StartGame() => gameStartEvent?.Invoke();

    private void CoinReceived()
    {
        currentCoin++;
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (coinToWin == currentCoin)
        {
            int currentLevel = GetCurrentLevelNumber();
            if (PlayerPrefs.GetInt("CurrentLvl") <= currentLevel)
                PlayerPrefs.SetInt("CurrentLvl", currentLevel + 1);

            AudioController.Play("WinSound");
            inGame = false;
            winEvent.Invoke();
        }
    }

    private void ResetCoins()
    {
        currentCoin = 0;
        foreach (var coin in allCoins)
            coin.gameObject.SetActive(true);
    }

    private void Lose() => returnToDrawEvent?.Invoke();

    public void Back()
    {
        if (inGame)
            returnToDrawEvent?.Invoke();
        else
            SceneController.StartSceneTransition(exitSceneIndex);
    }

    public static int GetCurrentLevelNumber() => SceneManager.GetActiveScene().buildIndex;
        
    private void ExitGameMode() => inGame = false;

    private void EnterGameMode() => inGame = true;
}
