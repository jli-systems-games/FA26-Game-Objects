using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class Upgrade
{
    public string upgradeName;          
    public double cost = 10;
    public double costMultiplier = 1.15;
    public double cpsIncrease = 1;
    public int level = 0;
    public TMP_Text ClickUpgradeText;
   
    public double cpclickIncrease = 0;

    [Header("Visual & UI")]
    public List<GameObject> levelObjects = new List<GameObject>(); 
    public TMP_Text buttonText;

    public bool allLevelsCompleted = false; // Flag to indicate if all levels are completed
    public bool allUpgradesMaxed = false; // Flag to indicate if all upgrades are maxed out

}
public class GameManager : MonoBehaviour
{
    public GameObject endGameCanvas;
    public GameObject mainGameCanvas;

    public bool allLevelsCompleted = false; // Flag to indicate if all levels are completed
    public bool allUpgradesMaxed = false; // Flag to indicate if all upgrades are maxed out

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

    allUpgradesMaxed = upgrades.Count > 0 &&
                       upgrades.TrueForAll(u =>
                           u != null && u.level >= u.levelObjects.Count);

    allLevelsCompleted = allUpgradesMaxed;

        if (allUpgradesMaxed && allLevelsCompleted)
        {
            EndGame();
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

    public void NextLevel()
    {
        //if all upgrades are maxed out go to next level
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
}