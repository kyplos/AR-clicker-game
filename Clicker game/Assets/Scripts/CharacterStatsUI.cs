using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class CharacterStatsUI : MonoBehaviour
{
    public CharacterStats characterStats;
    public TMP_Text damageText;
    public TMP_Text goldText;

    void Update()
    {
        if (characterStats != null)
        {
            damageText.text = "Damage: " + characterStats.damage.ToString();
            goldText.text = "Gold: " + characterStats.gold.ToString();
        }
    }
}