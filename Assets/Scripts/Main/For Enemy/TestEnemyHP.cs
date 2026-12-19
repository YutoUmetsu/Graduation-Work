using UnityEngine;

public class TestEnemyHP : MonoBehaviour
{
    [Header("HP設定")]
    [SerializeField] private int maxHp = 10;
    private int hp;

    [SerializeField] private int MyExp = 3;

    [Header("ボス判定")]
    [SerializeField] private bool isBossOrHigher = false;

    private PlayerEXP playerExp;
    private MonsterSpawner monsterSpawner;

    private bool isDead;
    private bool isInitialized;

    private int baseMaxHp;

    private void Start()
    {
        playerExp =
            FindFirstObjectByType<PlayerEXP>();

        monsterSpawner =
            FindFirstObjectByType<MonsterSpawner>();

        // 初期最大HPを保存
        baseMaxHp = maxHp;

        hp = maxHp;
        isInitialized = true;

        // 現在の難易度を適用
        UpgradeDifficulty(
            EnemyDifficultyManager.StatMultiplier
        );
    }

    private void Update()
    {
        HpCheck();
    }

    private void HpCheck()
    {
        if (hp > 0 || isDead)
            return;

        isDead = true;

        Debug.Log("[Enemy] 敵が撃破されました！");

        if (playerExp != null)
        {
            playerExp.AddExp(MyExp);
        }

        // 中ボス以上は雑魚数に含めない
        if (!isBossOrHigher && monsterSpawner != null)
        {
            monsterSpawner.DecreaseNormalMonsterCount();
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            ProcessHit(collision.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            ProcessHit(other.gameObject);
        }
    }

    private void ProcessHit(GameObject bulletObject)
    {
        if (isDead)
            return;

        ProjectileDamage projectile =
            bulletObject.GetComponent<ProjectileDamage>();

        int damage;

        if (projectile != null)
        {
            if (!projectile.CanDamage(gameObject))
                return;

            damage = projectile.GetDamage();
        }
        else
        {
            damage = 5;
        }

        hp -= damage;

        Debug.Log(
            $"[Enemy] {damage}ダメージ！ 残りHP: {hp}"
        );
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        hp -= damage;

        Debug.Log(
            $"[Enemy External Damage] " +
            $"{damage}ダメージ！ 残りHP: {hp}"
        );
    }

    // 難易度によるHP強化
    public void UpgradeDifficulty(float multiplier)
    {
        if (!isInitialized || isDead || hp <= 0)
            return;

        // 現在のHP割合を保存
        float hpRate = (float)hp / Mathf.Max(1, maxHp);

        // 初期最大HPから強化後の最大HPを計算
        maxHp = Mathf.CeilToInt(
            baseMaxHp * multiplier
        );

        // HP割合を維持
        hp = Mathf.Clamp(
            Mathf.CeilToInt(maxHp * hpRate),
            0,
            maxHp
        );
    }
}