using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject archerPrefab;
    public GameObject meleeTankPrefab;
    public GameObject dragonBossPrefab;
    public BossHPBar bossHealthBar;
    

    [Header("Wave Settings")]
    public float timeBetweenWaves = 5f;   // Countdown before next wave
    public float spawnOffsetFromCamera = 2f;

    [Header("Wave 1 Settings - Melee Only")]
    public int wave1TankCount = 5;

    [Header("Wave 2 Settings - Melee + Archer")]
    public int wave2TankCount = 5;
    public int wave2ArcherCount = 3;

    [Header("Wave 3 Settings - Dragon Boss")]
    public int wave3TankCount = 3;        // Some melee as support
    public int wave3ArcherCount = 2;      // Some archers as support
    // Dragon is always 1

    [Header("Timer UI")]
    public TMPro.TextMeshProUGUI waveTimerText;  // Drag timer UI here
    public TMPro.TextMeshProUGUI waveText;        // Shows current wave

    private int currentWave = 0;
    private bool isSpawning = false;
    private bool allWavesComplete = false;
    private float waveCountdown;
    private Camera mainCamera;
    private Transform player;
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        mainCamera = Camera.main;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        waveCountdown = timeBetweenWaves;

        // Start first wave
        StartCoroutine(StartNextWave());
    }

    void Update()
    {
        if (allWavesComplete) return;

        activeEnemies.RemoveAll(e => e == null);

        if (waveTimerText != null)
            waveTimerText.text = "Time: " +
                Mathf.CeilToInt(waveCountdown).ToString();

        if (!isSpawning && activeEnemies.Count == 0
            && currentWave > 0 && currentWave < 3)
        {
            // Save checkpoint when wave is cleared!
            if (GameManager.Instance != null)
                GameManager.Instance.SaveCheckpoint(currentWave);

            waveCountdown -= Time.deltaTime;

            if (waveText != null)
                waveText.text = "Wave " + currentWave +
                    " Complete!\nNext wave in: " +
                    Mathf.CeilToInt(waveCountdown) + "s";

            if (waveCountdown <= 0f)
            {
                waveCountdown = timeBetweenWaves;
                StartCoroutine(StartNextWave());
            }
        }
    }

    IEnumerator StartNextWave()
    {
        isSpawning = true;
        currentWave++;

        // Update wave display
        if (waveText != null)
            waveText.text = "Wave " + currentWave + " Starting!";

        Debug.Log("Starting Wave " + currentWave);

        // Small delay before spawning
        yield return new WaitForSeconds(2f);

        switch (currentWave)
        {
            case 1:
                yield return StartCoroutine(SpawnWave1());
                break;
            case 2:
                yield return StartCoroutine(SpawnWave2());
                break;
            case 3:
                yield return StartCoroutine(SpawnWave3());
                break;
        }

        isSpawning = false;

        // Update wave text after spawning
        if (waveText != null)
            waveText.text = "Wave " + currentWave;
    }

    // Wave 1: Melee Tanks only
    IEnumerator SpawnWave1()
    {
        if (waveText != null)
            waveText.text = "Wave 1 - Beware of Melee Enemies!";

        for (int i = 0; i < wave1TankCount; i++)
        {
            if (meleeTankPrefab != null)
            {
                Vector2 spawnPos = GetSpawnPositionOutsideCamera();
                GameObject tank = Instantiate(
                    meleeTankPrefab,
                    spawnPos,
                    Quaternion.identity
                );
                activeEnemies.Add(tank);

                // Small delay between each spawn
                yield return new WaitForSeconds(0.5f);
            }
        }

        Debug.Log("Wave 1 spawned: " + wave1TankCount + " Melee Tanks");
    }

    // Wave 2: Melee Tanks + Archers
    IEnumerator SpawnWave2()
    {
        if (waveText != null)
            waveText.text = "Wave 2 - Archers have arrived!";

        // Spawn tanks first
        for (int i = 0; i < wave2TankCount; i++)
        {
            if (meleeTankPrefab != null)
            {
                Vector2 spawnPos = GetSpawnPositionOutsideCamera();
                GameObject tank = Instantiate(
                    meleeTankPrefab,
                    spawnPos,
                    Quaternion.identity
                );
                activeEnemies.Add(tank);
                yield return new WaitForSeconds(0.5f);
            }
        }

        // Then spawn archers
        for (int i = 0; i < wave2ArcherCount; i++)
        {
            if (archerPrefab != null)
            {
                Vector2 spawnPos = GetSpawnPositionOutsideCamera();
                GameObject archer = Instantiate(
                    archerPrefab,
                    spawnPos,
                    Quaternion.identity
                );
                activeEnemies.Add(archer);
                yield return new WaitForSeconds(0.5f);
            }
        }

        Debug.Log("Wave 2 spawned: " + wave2TankCount +
            " Tanks + " + wave2ArcherCount + " Archers");
    }

    // Wave 3: Dragon Boss + Support enemies
    IEnumerator SpawnWave3()
    {
        if (waveText != null)
            waveText.text = "Wave 3 - The Dragon Awakens!";

        // Spawn support enemies first
        for (int i = 0; i < wave3TankCount; i++)
        {
            if (meleeTankPrefab != null)
            {
                Vector2 spawnPos = GetSpawnPositionOutsideCamera();
                GameObject tank = Instantiate(
                    meleeTankPrefab,
                    spawnPos,
                    Quaternion.identity
                );

                
                activeEnemies.Add(tank);
                yield return new WaitForSeconds(0.5f);
            }
        }

        for (int i = 0; i < wave3ArcherCount; i++)
        {
            if (archerPrefab != null)
            {
                Vector2 spawnPos = GetSpawnPositionOutsideCamera();
                GameObject archer = Instantiate(
                    archerPrefab,
                    spawnPos,
                    Quaternion.identity
                );
                activeEnemies.Add(archer);
                yield return new WaitForSeconds(0.5f);
            }
        }

        // Spawn Dragon Boss last for dramatic effect
        yield return new WaitForSeconds(2f);

        if (waveText != null)
            waveText.text = "⚠️ DRAGON BOSS INCOMING! ⚠️";

        if (dragonBossPrefab != null)
        {
            // Spawn dragon directly above player for drama
            Vector2 dragonSpawnPos = GetSpawnPositionOutsideCamera();
            GameObject dragon = Instantiate(
                dragonBossPrefab,
                dragonSpawnPos,
                Quaternion.identity
            );

            DragonHP dragonHP = dragon.GetComponent<DragonHP>();
                if (dragonHP != null && bossHealthBar != null)
                {
                    dragonHP.bossHPBar = bossHealthBar;
                    Debug.Log("BossHPBar assigned to Dragon!");
                }
                else
                {
                    if (dragonHP == null)
                        Debug.LogWarning("DragonHP not found on Dragon!");
                    if (bossHealthBar == null)
                        Debug.LogWarning("BossHPBar not assigned in EnemySpawner!");
                }

            activeEnemies.Add(dragon);
        }

        Debug.Log("Wave 3 spawned: Dragon Boss + support enemies");
    }

    Vector2 GetSpawnPositionOutsideCamera()
    {
        float camHeight = mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        int side = Random.Range(0, 4);
        Vector2 center = player != null ?
            (Vector2)player.position :
            (Vector2)mainCamera.transform.position;

        Vector2 spawnPos = Vector2.zero;

        switch (side)
        {
            case 0: // Top
                spawnPos = new Vector2(
                    center.x + Random.Range(-camWidth, camWidth),
                    center.y + camHeight + spawnOffsetFromCamera
                );
                break;
            case 1: // Bottom
                spawnPos = new Vector2(
                    center.x + Random.Range(-camWidth, camWidth),
                    center.y - camHeight - spawnOffsetFromCamera
                );
                break;
            case 2: // Left
                spawnPos = new Vector2(
                    center.x - camWidth - spawnOffsetFromCamera,
                    center.y + Random.Range(-camHeight, camHeight)
                );
                break;
            case 3: // Right
                spawnPos = new Vector2(
                    center.x + camWidth + spawnOffsetFromCamera,
                    center.y + Random.Range(-camHeight, camHeight)
                );
                break;
        }

        return spawnPos;
    }

    // Add restart from checkpoint method
    public void RestartFromWave(int wave)
    {
        StopAllCoroutines();
        activeEnemies.RemoveAll(e => e == null);

        // Destroy remaining enemies
        foreach (GameObject enemy in activeEnemies)
            if (enemy != null) Destroy(enemy);

        activeEnemies.Clear();
        allWavesComplete = false;

        // Start from checkpoint wave
        currentWave = wave;
        waveCountdown = timeBetweenWaves;

        StartCoroutine(StartNextWave());

        Debug.Log("Restarting from Wave " + (wave + 1));
    }

    void OnDrawGizmos()
    {
        if (mainCamera == null) return;
        float camHeight = mainCamera.orthographicSize +
            spawnOffsetFromCamera;
        float camWidth = (mainCamera.orthographicSize *
            mainCamera.aspect) + spawnOffsetFromCamera;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            mainCamera.transform.position,
            new Vector3(camWidth * 2, camHeight * 2, 0)
        );
    }

    internal void CleanUpAllEnemies()
    {
        throw new System.NotImplementedException();
    }
}