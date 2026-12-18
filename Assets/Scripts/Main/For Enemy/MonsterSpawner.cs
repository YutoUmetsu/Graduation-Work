using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player;

    [Header("雑魚モンスター")]
    [SerializeField] private List<GameObject> normalMonsterPrefabs = new List<GameObject>();
    [SerializeField] private float spawnInterval = 1.0f;
    [SerializeField] private float spawnDistance = 10.0f;

    [Header("中ボス（複数種類からランダム）")]
    [SerializeField] private List<GameObject> middleBossPrefabs = new List<GameObject>();
    [SerializeField] private int normalSpawnsForMiddleBoss = 50;

    [Header("ボス・間隔短縮設定")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private int middleBossSpawnsForBoss = 5;
    [SerializeField] private float bossSpawnIntervalMultiplier = 0.7f; // ボス召喚ごとに間隔を0.7倍に短縮
    [SerializeField] private float minSpawnInterval = 0.2f;             // 短縮の下限（秒）

    [Header("雑魚モンスター上限")]
    [SerializeField] private int maxNormalMonsters = 150;

    private float spawnTimer;
    private int normalMonsterCount;
    private int normalSpawnedSinceMiddleBoss;
    private int middleBossSpawnedSinceBoss;

    public float SpawnInterval
    {
        get => spawnInterval;
        set => spawnInterval = Mathf.Max(minSpawnInterval, value);
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnNormalMonster();
            spawnTimer = 0f;
        }
    }

    private void SpawnNormalMonster()
    {
        if (normalMonsterCount >= maxNormalMonsters)
            return;

        if (player == null || normalMonsterPrefabs.Count == 0)
            return;

        int index = Random.Range(0, normalMonsterPrefabs.Count);
        Debug.Log($"【抽選】選ばれたインデックス: {index} (リストの総数: {normalMonsterPrefabs.Count})");

        GameObject prefab = normalMonsterPrefabs[index];

        if (prefab == null)
        {
            Debug.LogWarning($"【警告】インデックス {index} のプレハブが null（空っぽ）です！");
            return;
        }

        Vector3 spawnPosition = GetSpawnPositionAroundPlayer();
        Instantiate(prefab, spawnPosition, Quaternion.identity);

        normalMonsterCount++;
        normalSpawnedSinceMiddleBoss++;
        Debug.Log($"【生成成功】「{prefab.name}」をスポーンしました！ (現在の雑魚数: {normalMonsterCount} / 中ボスまで: {normalSpawnedSinceMiddleBoss}/{normalSpawnsForMiddleBoss})");

        if (normalSpawnedSinceMiddleBoss >= normalSpawnsForMiddleBoss)
        {
            normalSpawnedSinceMiddleBoss = 0;
            SpawnMiddleBoss();
        }
    }

    public void SpawnMiddleBoss()
    {
        if (player == null || middleBossPrefabs.Count == 0)
            return;

        int index = Random.Range(0, middleBossPrefabs.Count);
        GameObject selectedMiddleBoss = middleBossPrefabs[index];

        if (selectedMiddleBoss == null)
        {
            Debug.LogWarning($"【警告】中ボスインデックス {index} のプレハブが null です！");
            return;
        }

        Vector3 spawnPosition = GetSpawnPositionAroundPlayer();
        Instantiate(selectedMiddleBoss, spawnPosition, Quaternion.identity);

        middleBossSpawnedSinceBoss++;
        Debug.Log($"【中ボス出現】「{selectedMiddleBoss.name}」をスポーンしました！ (ボスまで: {middleBossSpawnedSinceBoss}/{middleBossSpawnsForBoss})");

        if (middleBossSpawnedSinceBoss >= middleBossSpawnsForBoss)
        {
            middleBossSpawnedSinceBoss = 0;
            SpawnBoss();
        }
    }

    public void SpawnBoss()
    {
        if (bossPrefab == null || player == null)
        {
            spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval * bossSpawnIntervalMultiplier);

            return;
        }

        Vector3 spawnPosition = GetSpawnPositionAroundPlayer();
        Instantiate(bossPrefab, spawnPosition, Quaternion.identity);

        // ボス召喚時に雑魚召喚間隔を永続短縮
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval * bossSpawnIntervalMultiplier);
        Debug.Log($"【ボス出現】「{bossPrefab.name}」をスポーン！ 雑魚召喚間隔が {spawnInterval:F2} 秒に短縮されました。");
    }

    public void DecreaseNormalMonsterCount()
    {
        normalMonsterCount = Mathf.Max(0, normalMonsterCount - 1);
    }

    private Vector3 GetSpawnPositionAroundPlayer()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector3 spawnPosition = player.position;
        spawnPosition.x += randomDirection.x * spawnDistance;
        spawnPosition.z += randomDirection.y * spawnDistance;

        return spawnPosition;
    }
}