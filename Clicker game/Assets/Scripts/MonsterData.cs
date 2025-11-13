using UnityEngine;

[CreateAssetMenu(fileName = "NewMonster", menuName = "Game/Monster")]
public class MonsterData : ScriptableObject
{
    public string monsterName;
    public int maxHealth;
}