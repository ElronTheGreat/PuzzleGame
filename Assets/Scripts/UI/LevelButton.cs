using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private GameObject openIcon;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TMP_Text levelText;

    private int levelNumber;

    public void Setup(int levelNumber, bool isUnlocked)
    {
        this.levelNumber = levelNumber;

        if (levelText != null)
            levelText.text = levelNumber.ToString();

        openIcon.SetActive(isUnlocked);
        lockIcon.SetActive(!isUnlocked);
    }

    public void OpenLevel() => SceneController.StartSceneTransition(levelNumber);
}
