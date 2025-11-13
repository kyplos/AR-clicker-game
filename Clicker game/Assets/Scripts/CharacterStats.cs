using UnityEngine;
using TMPro;

public class CharacterStats : MonoBehaviour
{
    public TextMeshProUGUI damageUpgradeCostText;
    public TextMeshProUGUI goldUpgradeCostText;

    public int damage = 1;
    public int damageUpgradeLevel = 0;
    public int damageUpgradeCost = 10;

    public int gold = 0;
    public int goldPerMonster = 5;
    public int goldUpgradeLevel = 0;
    public int goldUpgradeCost = 10;

    void Start()
    {
        RefreshUpgradeCostText();
    }
    
    public void RefreshUpgradeCostText()
    {
        if (damageUpgradeCostText != null)
            damageUpgradeCostText.text = damageUpgradeCost.ToString();
        if (goldUpgradeCostText != null)
            goldUpgradeCostText.text = goldUpgradeCost.ToString();
    }
    
    public bool UpgradeDamage()
    {
        if (gold >= damageUpgradeCost)
        {
            gold -= damageUpgradeCost;
            damage += 1;
            damageUpgradeLevel++;
            damageUpgradeCost += 5;

            Debug.Log("Damage upgraded! New damage: " + damage + ", next upgrade cost: " + damageUpgradeCost);

            RefreshUpgradeCostText();
            return true;
        }
        Debug.Log("Not enough gold to upgrade damage!");
        return false;
    }
    
    public void UpgradeDamageButton()
    {
        UpgradeDamage();
    }

    public bool UpgradeGoldPerMonster()
    {
        if (gold >= goldUpgradeCost)
        {
            gold -= goldUpgradeCost;
            goldPerMonster += 1;
            goldUpgradeLevel++;
            goldUpgradeCost += 5;

            Debug.Log("Gold per monster upgraded! New gold per monster: " + goldPerMonster + ", next upgrade cost: " + goldUpgradeCost);

            RefreshUpgradeCostText();
            return true;
        }

        Debug.Log("Not enough gold to upgrade gold per monster!");
        return false;
    }

    public void UpgradeGoldPerMonsterButton()
    {
        UpgradeGoldPerMonster();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log("Gold increased! New gold: " + gold);
        RefreshUpgradeCostText();
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            Debug.Log("Spent " + amount + " gold. Gold left: " + gold);
            RefreshUpgradeCostText();
            return true;
        }
        Debug.Log("Not enough gold!");
        return false;
    }
}