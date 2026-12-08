using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]

public class Level
{
    public string levelName;

    public GameObject levelObjects;
    public GameObject levelCanvas;

    public GameObject galleryhouse;
}
[System.Serializable]
public class Upgrade
{
    public string upgradeName;
    public int levelIndex = 0; // Which game level this upgrade belongs to

    public double cost = 10;
    public double costMultiplier = 1.15;
    public double cpsIncrease = 1;
    public int level = 0;

    public TMP_Text ClickUpgradeText;
    public double cpclickIncrease = 0;

    [Header("Visual & UI")]
    public List<GameObject> levelObjects = new List<GameObject>();
    public TMP_Text buttonText;
    }
public class GameManager : MonoBehaviour
{


    [Header("Canvas References")]
    public GameObject endGameCanvas;
    public GameObject mainGameCanvas;
    public GameObject galleryCanvas;


    [Header("Camera References")]
    public GameObject mainCamera;
    public GameObject newCamera;




    public bool allLevelsCompleted = false; // Flag to indicate if all levels are completed
    public bool allUpgradesMaxed = false; // Flag to indicate if all upgrades are maxed out



    [Header("Level System")]
    public List<Level> levels = new List<Level>();
    public int currentLevelIndex = 0;
    public GameObject nextLevelButton;

    [Header("Currency")]
    public double coins = 0;
    public double coinsPerClick = 1;
    public double coinsPerSecond = 0;

    [Header("Upgrades List")]
    public List<Upgrade> upgrades = new List<Upgrade>();


    [Header("Main UI")]
    public TMP_Text coinsText;
    public TMP_Text cpsText;

    public TMP_Text cpClickText;


    void Start()
    {
        // Activate the correct level
        for (int i = 0; i < levels.Count; i++)
        {
            bool isCurrentLevel = (i == currentLevelIndex);

            levels[i].levelObjects.SetActive(isCurrentLevel);
            levels[i].levelCanvas.SetActive(isCurrentLevel);
        }

        // Your existing upgrade setup
        foreach (Upgrade u in upgrades)
        {
            for (int i = 0; i < u.levelObjects.Count; i++)
            {
                if (u.levelObjects[i] != null)
                {
                    u.levelObjects[i].SetActive(i < u.level);
                }
            }
        }
    }

    void Update()
    {
        coins += coinsPerSecond * Time.deltaTime;
        UpdateUI();

        // Only check upgrades belonging to the current level
        allUpgradesMaxed = upgrades.Exists(u => u != null && u.levelIndex == currentLevelIndex) &&
                           upgrades.TrueForAll(u =>
                               u == null ||
                               u.levelIndex != currentLevelIndex ||
                               u.level >= u.levelObjects.Count);

        // Show Next Level button when current level upgrades are completed
        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(allUpgradesMaxed);
        }
    }

    public void ClickCoin()
    {
        coins += coinsPerClick;
    }

    public void BuyUpgrade(int upgradeIndex)
    {
        if (upgradeIndex < 0 || upgradeIndex >= upgrades.Count) return;

        Upgrade u = upgrades[upgradeIndex];

        // Stop if all objects in the list are already unlocked
        if (u.level >= u.levelObjects.Count) return;

        if (coins >= u.cost)
        {
            coins -= u.cost;

            if (u.levelObjects[u.level] != null)
            {
                u.levelObjects[u.level].SetActive(true);
            }

            u.level++;
            coinsPerSecond += u.cpsIncrease;
            u.cost = System.Math.Round(u.cost * u.costMultiplier);
        }
    }

    public void BuyClickUpgrade(int upgradeIndex)
    {
        if (upgradeIndex < 0 || upgradeIndex >= upgrades.Count) return;
        Upgrade u = upgrades[upgradeIndex];
        // Stop if all objects in the list are already unlocked
        if (u.level >= u.levelObjects.Count) return;
        if (coins >= u.cost)
        {
            coins -= u.cost;
            if (u.levelObjects[u.level] != null)
            {
                u.levelObjects[u.level].SetActive(true);
            }
            u.level++;
            coinsPerClick *= u.cpclickIncrease;
            u.cost = System.Math.Round(u.cost * u.costMultiplier);
        }
    }

    public void EndGame()
    {
                // End the game
                Debug.Log("Game Over! All upgrades maxed out and all levels completed.");
                // You can add additional logic here, such as showing a game over screen or restarting the game.
                endGameCanvas.SetActive(true);
                mainGameCanvas.SetActive(false);


    }

  

    void UpdateUI()
    {
        coinsText.text = "Coins: " + coins.ToString("F0");
        cpsText.text = coinsPerSecond.ToString("F1") + " / sec";
        cpClickText.text = coinsPerClick.ToString("F1") + " / click";

        foreach (Upgrade u in upgrades)
        {
            if (u.buttonText != null)
            {
                // Check if the player has unlocked every object
                if (u.level >= u.levelObjects.Count)
                {
                    u.buttonText.text = $"{u.upgradeName} (MAX)\nMax Reached";
                }
                else
                {
                    u.buttonText.text = $"{u.upgradeName} (Lvl {u.level})\nCost: {u.cost}";
                }
            }
        }
    }
    public void NextLevel()
    {
        // Make sure all upgrades are completed
        if (!allUpgradesMaxed)
        {
            Debug.Log("Complete all upgrades first!");
            return;
        }

        // Make sure another level exists
        if (currentLevelIndex >= levels.Count - 1)
        {
            Debug.Log("All levels completed!");
            return;
        }

        // Turn off current level
        levels[currentLevelIndex].levelObjects.SetActive(false);
        levels[currentLevelIndex].levelCanvas.SetActive(false);

        // Move to next level
        currentLevelIndex++;

        // Turn on next level
        levels[currentLevelIndex].levelObjects.SetActive(true);
        levels[currentLevelIndex].levelCanvas.SetActive(true);
        levels[currentLevelIndex-1].galleryhouse.SetActive(true);

        Debug.Log("Moved to " + levels[currentLevelIndex].levelName);

        nextLevelButton.SetActive(false);
    }

    public void GalleryCam()
    {
        newCamera.SetActive(true);
        mainCamera.SetActive(false);
        
        galleryCanvas.SetActive(true);
        mainGameCanvas.SetActive(false);
        

    }
    public void MainCam()
    {
        mainCamera.SetActive(true);
        newCamera.SetActive(false);
        mainGameCanvas.SetActive(true);
        galleryCanvas.SetActive(false);
    }
}