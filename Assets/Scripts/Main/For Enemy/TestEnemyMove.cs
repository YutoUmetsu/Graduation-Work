using UnityEngine;

public class TestEnemyMove : MonoBehaviour
{
    private Transform player;

    [SerializeField] private float speed = 3f;

    [Header("プレイヤーに与えるダメージ")]
    [SerializeField] private int Edamage = 10;

    private int baseDamage;
    private bool isInitialized;

    private void Start()
    {
        // 初期攻撃力を保存
        baseDamage = Edamage;
        isInitialized = true;

        // 現在の難易度を適用
        UpgradeDifficulty(
            EnemyDifficultyManager.StatMultiplier
        );

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning(
                "Playerタグのオブジェクトが見つかりません。"
            );
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        // プレイヤーへの方向
        Vector3 direction =
            player.position - transform.position;

        direction.Normalize();

        // 移動
        transform.position +=
            direction * speed * Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHp playerHP =
                collision.gameObject.GetComponent<PlayerHp>();

            if (playerHP != null)
            {
                playerHP.TakeDamage(Edamage, gameObject);
            }
        }
    }

    // 難易度による攻撃力強化
    public void UpgradeDifficulty(float multiplier)
    {
        if (!isInitialized)
            return;

        Edamage = Mathf.CeilToInt(
            baseDamage * multiplier
        );
    }
}