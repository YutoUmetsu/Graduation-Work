using UnityEngine;

public class Enemy_03 : MonoBehaviour
{
    private PlayerMove player;
    private PlayerEXP playerExp;
    private MonsterSpawner monsterSpawner;

    private float StanTime;

    [SerializeField] private GameObject Bullet;

    [SerializeField] private float AttackChargeTime = 3;
    private float AttackChargeCount = 0;

    [Header("HP設定")]
    [SerializeField] private int maxHp = 10;
    public int HP;

    [SerializeField] private int AttackPow = 1;

    [SerializeField] private int MyExp;

    [Header("ボス判定")]
    [SerializeField] private bool isBossOrHigher = false;

    private bool isDead;
    private bool isInitialized;

    private int baseMaxHp;
    private int baseAttackPow;

    private void Start()
    {
        playerExp =
            FindFirstObjectByType<PlayerEXP>();

        player =
            FindFirstObjectByType<PlayerMove>();

        monsterSpawner =
            FindFirstObjectByType<MonsterSpawner>();

        // 初期ステータスを保存
        baseMaxHp = maxHp;
        baseAttackPow = AttackPow;

        HP = maxHp;
        isInitialized = true;

        // 現在の難易度を適用
        UpgradeDifficulty(
            EnemyDifficultyManager.StatMultiplier
        );
    }

    private void Update()
    {
        if (HP <= 0)
        {
            Die();
            return;
        }

        if (StanTime > 0)
        {
            StanTime -= Time.deltaTime;
            return;
        }

        if (player == null)
            return;

        transform.LookAt(player.transform.position);

        if (Vector3.Distance(
            player.transform.position,
            transform.position) > 3)
        {
            transform.position +=
                transform.forward * Time.deltaTime;
        }
        else
        {
            if (AttackChargeCount > 0)
            {
                AttackChargeCount -= Time.deltaTime;
            }
            else
            {
                AttackChargeCount = AttackChargeTime;

                if (Bullet != null)
                {
                    Instantiate(
                        Bullet,
                        transform.position,
                        transform.rotation
                    );
                }
            }
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("[Enemy_03] 敵が撃破されました！");

        if (playerExp != null)
        {
            playerExp.AddExp(MyExp);
        }

        if (!isBossOrHigher && monsterSpawner != null)
        {
            monsterSpawner.DecreaseNormalMonsterCount();
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHp playerHp =
                collision.gameObject.GetComponent<PlayerHp>();

            if (playerHp != null)
            {
                playerHp.TakeDamage(AttackPow, gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Bullet"))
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

        HP -= damage;

        Debug.Log(
            $"[Enemy_03] {damage}ダメージ！ 残りHP: {HP}"
        );
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        HP -= damage;

        Debug.Log(
            $"[Enemy_03 External Damage] " +
            $"{damage}ダメージ！ 残りHP: {HP}"
        );
    }

    public void EnemyStan(float num)
    {
        StanTime = num;
    }

    // 難易度によるHP・攻撃力強化
    public void UpgradeDifficulty(float multiplier)
    {
        if (!isInitialized || isDead || HP <= 0)
            return;

        float hpRate = (float)HP / Mathf.Max(1, maxHp);

        maxHp = Mathf.CeilToInt(
            baseMaxHp * multiplier
        );

        HP = Mathf.Clamp(
            Mathf.CeilToInt(maxHp * hpRate),
            0,
            maxHp
        );

        AttackPow = Mathf.CeilToInt(
            baseAttackPow * multiplier
        );
    }
}