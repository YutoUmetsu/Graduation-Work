using UnityEngine;

public class Enemy_02 : MonoBehaviour
{
    private PlayerMove player;
    private PlayerEXP playerEXP;
    private MonsterSpawner monsterSpawner;

    private float StanTime;

    [SerializeField] private float AttackChargeTime = 3;
    private float AttackChargeCount = 0;

    [Header("HP設定")]
    [SerializeField] private int maxHp = 10;
    public int HP;

    [SerializeField] private int AttackPow;

    [SerializeField] private float MoveTime = 1;
    private float MoveCount = 0;

    private Vector3 PlayerPos;
    private Vector3 MyPos;

    [SerializeField] private int MyEXP;

    [Header("ボス判定")]
    [SerializeField] private bool isBossOrHigher = false;

    private bool isDead;
    private bool isInitialized;

    private int baseMaxHp;
    private int baseAttackPow;

    [SerializeField]
    private int PoisonNum;
    [SerializeField]
    private int PoisonInterval;
    [SerializeField]
    private int PoisonTime;


    private void Start()
    {
        playerEXP =
            FindFirstObjectByType<PlayerEXP>();

        player =
            FindFirstObjectByType<PlayerMove>();

        monsterSpawner =
            FindFirstObjectByType<MonsterSpawner>();

        MyPos = transform.position;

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

        if (AttackChargeCount < AttackChargeTime)
        {
            AttackChargeCount += Time.deltaTime;

            if (player != null)
            {
                PlayerPos = player.transform.position;
            }
        }
        else
        {
            if (MoveCount < MoveTime)
            {
                MoveCount += Time.deltaTime;
                MoveCount = Mathf.Min(MoveCount, MoveTime);

                transform.position = Vector3.Lerp(
                    MyPos,
                    PlayerPos,
                    MoveCount / MoveTime
                );
            }
            else
            {
                AttackChargeCount = 0;
                MoveCount = 0;
                MyPos = transform.position;
            }
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("[Enemy_02] 敵が撃破されました！");

        if (playerEXP != null)
        {
            playerEXP.AddExp(MyEXP);
        }

        if (!isBossOrHigher && monsterSpawner != null)
        {
            monsterSpawner.DecreaseNormalMonsterCount();
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            ProcessHit(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            ProcessHit(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHp playerHp =
                collision.gameObject.GetComponent<PlayerHp>();

            Abnormalcondition.PoisonDamegeNum = PoisonNum;
            Abnormalcondition.PoisonInterval = PoisonInterval;
            Abnormalcondition.PoisonTime = PoisonTime;


            if (playerHp != null)
            {
                playerHp.TakeDamage(AttackPow, gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Bullet"))
        {
            ProcessHit(collision.gameObject.gameObject);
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
            $"[Enemy_02] {damage}ダメージ！ 残りHP: {HP}"
        );
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        HP -= damage;

        Debug.Log(
            $"[Enemy_02 External Damage] " +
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