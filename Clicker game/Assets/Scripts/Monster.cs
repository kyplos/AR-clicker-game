using UnityEngine;
using UnityEngine.InputSystem; 

public class Monster : MonoBehaviour
{
	public event System.Action<Monster> OnMonsterDied;
    public MonsterData data;
    private int currentHealth;
    private CharacterStats playerStats;

    void Start()
    {
        currentHealth = data.maxHealth;
        playerStats = FindObjectOfType<CharacterStats>();
        if (playerStats == null)
        {
            Debug.LogError("CharacterStats not found in scene!");
        }
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryDetectMonster(Mouse.current.position.ReadValue());
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            TryDetectMonster(Touchscreen.current.primaryTouch.position.ReadValue());
        }
    }

    void TryDetectMonster(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform == transform)
            {
                TakeDamageFromPlayer();
            }
        }
    }

    void TakeDamageFromPlayer()
    {
        if (playerStats != null)
        {
            TakeDamage(playerStats.damage);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(data.monsterName + " took " + damage + " damage! " + currentHealth + " HP left.");
        if (currentHealth <= 0)
            Die();
    }

    void Die()
	{
    Debug.Log(data.monsterName + " has been defeated!");
    if (playerStats != null)
    {
        playerStats.AddGold(playerStats.goldPerMonster);
    }
    OnMonsterDied?.Invoke(this);
    Destroy(gameObject);
	}
}