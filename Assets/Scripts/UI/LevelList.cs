using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelList : MonoBehaviour
{
    [SerializeField] private LevelButton[] levelButtons;

    private void Awake()
    {
        int currentUnlockedLevel = PlayerPrefs.GetInt("CurrentLvl", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = levelNumber <= currentUnlockedLevel;

            levelButtons[i].Setup(levelNumber, isUnlocked);
        }
    }
}
