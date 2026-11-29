using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class Upgrade
{
    public string upgradeName;          // e.g., "Lemonade Stand"
    public double cost = 10;
    public double costMultiplier = 1.15;
    public double cpsIncrease = 1;
    public int level = 0;

    [Header("Visual & UI")]
    public List<GameObject> levelObjects = new List<GameObject>(); // Drag all objects for this upgrade here in order
    public TMP_Text buttonText;
}
public class GameManager : MonoBehaviour
{

    [Header("Currency")]
    public double coins = 0;
    public double coinsPerClick = 1;
    public double coinsPerSecond = 0;

    [Header("Upgrades List")]
    public List<Upgrade> upgrades = new List<Upgrade>();

    [Header("Main UI")]
    public TMP_Text coinsText;
    public TMP_Text cpsText;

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

    void UpdateUI()
    {
        coinsText.text = "Coins: " + coins.ToString("F0");
        cpsText.text = coinsPerSecond.ToString("F1") + " / sec";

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