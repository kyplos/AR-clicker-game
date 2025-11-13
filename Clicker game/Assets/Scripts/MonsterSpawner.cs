using UnityEngine;
using System.Collections;

public class MonsterSpawner : MonoBehaviour
{
    public GameObject monsterPrefab;
    public MonsterData monsterData;
    public Transform spawnPoint;

    private GameObject currentMonster;

    void Start()
    {
        SpawnMonster();
    }

    void SpawnMonster()
    {
        if (spawnPoint != null)
            currentMonster = Instantiate(monsterPrefab, spawnPoint.position, Quaternion.identity);
        else
            currentMonster = Instantiate(monsterPrefab, Vector3.zero, Quaternion.identity);

        Monster monsterScript = currentMonster.GetComponent<Monster>();
        if (monsterScript != null)
        {
            monsterScript.data = monsterData;
            monsterScript.OnMonsterDied += OnMonsterDied;
        }
        else
        {
            Debug.LogError("Monster script missing on prefab!");
        }
    }
    
    void OnMonsterDied(Monster monster)
    {
        monster.OnMonsterDied -= OnMonsterDied;
        StartCoroutine(SpawnWithDelay(1f));
    }

    IEnumerator SpawnWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnMonster();
    }
}