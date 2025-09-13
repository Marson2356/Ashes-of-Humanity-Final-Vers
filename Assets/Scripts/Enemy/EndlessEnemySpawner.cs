using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EndlessEnemySpawner : MonoBehaviour
{
    [SerializeField] private List<EnemySO> allEnemies; 
    [SerializeField] private List<Transform> spawnPoints; 
    [SerializeField] private float baseSpawnDelay = 2f;  
    [SerializeField] private float wavePause = 5f;
    
    public static int nextWaveDay; 
    
    public static event Action NextWave;

    private void Start()
    {
        nextWaveDay = Random.Range(5, 15); 
        StartCoroutine(SpawnLoop());
        NextWave?.Invoke();
    }

    private void Update()
    {
        NextWave?.Invoke();
    }

    private IEnumerator SpawnLoop()
    {
        while (true) 
        {
            int currentDay = PlayerPrefsControler.GetDayCount;

            if (currentDay >= nextWaveDay)
            {
                Debug.Log($"--- Хвиля у День {currentDay} ---");

                int enemyCount = Mathf.RoundToInt(5 + currentDay * 2f);
                float spawnDelay = Mathf.Max(0.2f, baseSpawnDelay - (currentDay * 0.05f));

                var available = allEnemies.FindAll(e => e.dayToUnlock <= currentDay);

                for (int i = 0; i < enemyCount; i++)
                {
                    Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
                    EnemySO enemyData = available[Random.Range(0, available.Count)];
                    Instantiate(enemyData.GetRandomPrefab(), spawnPoint.position, Quaternion.identity);
                    yield return new WaitForSeconds(spawnDelay);
                }

                yield return new WaitForSeconds(wavePause);

                int randomInterval = Random.Range(5, 15); 
                nextWaveDay = currentDay + randomInterval;
                Debug.Log($"Наступна хвиля буде у День {nextWaveDay}");
                
                NextWave?.Invoke();
            }

            yield return null; 
        }
    }
}
