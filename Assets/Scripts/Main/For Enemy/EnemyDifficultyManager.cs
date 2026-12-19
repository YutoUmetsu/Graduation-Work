using UnityEngine;

public class EnemyDifficultyManager : MonoBehaviour
{
    public static EnemyDifficultyManager Instance { get; private set; }

    [Header("ã≠âªä‘äu")]
    [SerializeField] private float upgradeInterval = 90f;

    [Header("HPÅEçUåÇóÕÇÃã≠âªî{ó¶")]
    [SerializeField] private float enemyStatMultiplier = 1.5f;

    [Header("ÉXÉ|Å[Éìä‘äuÇÃíZèkî{ó¶")]
    [SerializeField] private float spawnIntervalMultiplier = 0.7f;

    [Header("ÉXÉ|Å[Éìä«óù")]
    [SerializeField] private MonsterSpawner monsterSpawner;

    private float timer;
    private int upgradeCount;

    public int UpgradeCount => upgradeCount;

    public float CurrentStatMultiplier =>
        Mathf.Pow(enemyStatMultiplier, upgradeCount);

    // äeÉGÉlÉ~Å[Ç©ÇÁéQè∆Ç∑ÇÈó›êœî{ó¶
    public static float StatMultiplier =>
        Instance != null ? Instance.CurrentStatMultiplier : 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (monsterSpawner == null)
        {
            monsterSpawner =
                FindFirstObjectByType<MonsterSpawner>();
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float interval = Mathf.Max(0.01f, upgradeInterval);

        while (timer >= interval)
        {
            timer -= interval;
            UpgradeDifficulty();
        }
    }

    private void UpgradeDifficulty()
    {
        upgradeCount++;

        float multiplier = CurrentStatMultiplier;

        // Enemy_01ÇÃHPã≠âª
        foreach (TestEnemyHP enemy in
            FindObjectsByType<TestEnemyHP>(
                FindObjectsSortMode.None))
        {
            enemy.UpgradeDifficulty(multiplier);
        }

        // Enemy_01ÇÃçUåÇóÕã≠âª
        foreach (TestEnemyMove enemy in
            FindObjectsByType<TestEnemyMove>(
                FindObjectsSortMode.None))
        {
            enemy.UpgradeDifficulty(multiplier);
        }

        // Enemy_02ÇÃã≠âª
        foreach (Enemy_02 enemy in
            FindObjectsByType<Enemy_02>(
                FindObjectsSortMode.None))
        {
            enemy.UpgradeDifficulty(multiplier);
        }

        // Enemy_03ÇÃã≠âª
        foreach (Enemy_03 enemy in
            FindObjectsByType<Enemy_03>(
                FindObjectsSortMode.None))
        {
            enemy.UpgradeDifficulty(multiplier);
        }

        // Enemy_03ÇÃä˘Ç…î≠éÀÇ≥ÇÍÇƒÇ¢ÇÈíeÇ‡ã≠âª
        foreach (Enemy_03Bullet bullet in
            FindObjectsByType<Enemy_03Bullet>(
                FindObjectsSortMode.None))
        {
            bullet.UpgradeDifficulty(multiplier);
        }

        // ÉXÉ|Å[Éìä‘äuíZèk
        if (monsterSpawner != null)
        {
            monsterSpawner.SpawnInterval *=
                spawnIntervalMultiplier;
        }

        Debug.Log(
            $"ÅyìÔà’ìxè„è∏ÅzëÊ{upgradeCount}íiäK " +
            $"ó›êœã≠âªî{ó¶ÅF{multiplier:F3}î{"
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}