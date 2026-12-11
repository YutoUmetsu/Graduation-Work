using System.Collections.Generic;
using UnityEngine;

public class ExplosionSpecialAction : MonoBehaviour
{
    [Header("爆発・持続設定")]
    [SerializeField] private float radius = 5.0f;       // 直径10m ＝ 半径5m
    [SerializeField] private float duration = 2.0f;     // 2秒間持続
    [SerializeField] private bool hitOncePerEnemy = true; // true: 同じ敵には1回だけ / false: 持続中ずっとヒット
    [SerializeField] private string enemyTag = "Enemy";

    private AllyStatus allyStatus;
    private readonly HashSet<int> hitTargetIds = new HashSet<int>();
    private int calculatedDamage;

    private void Start()
    {
        // 発動者から離れてその場に固定
        transform.SetParent(null);

        allyStatus = Object.FindFirstObjectByType<AllyStatus>();

        // プレイヤーのレベル X を取得してダメージ計算: 20 * X
        int playerLevel = 1;
        PlayerEXP playerEXP = Object.FindFirstObjectByType<PlayerEXP>();
        if (playerEXP != null)
        {
            playerLevel = playerEXP.Level;
        }
        calculatedDamage = 20 * playerLevel;

        // 発生瞬間に1回目の判定を実行
        ExecuteExplosion();

        // 2秒後に破棄（破棄時にEndSpecialが呼ばれる）
        Destroy(gameObject, duration);
    }

    private void Update()
    {
        // 1体につき1回制限の場合は、2秒間の間に後から範囲に入った敵へも1回だけ当てる
        if (hitOncePerEnemy)
        {
            ExecuteExplosion();
        }
        else
        {
            // 毎フレーム継続ダメージ（必要に応じて間隔調整も可）
            ExecuteExplosion();
        }
    }

    private void ExecuteExplosion()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hitColliders)
        {
            if (!col.CompareTag(enemyTag))
                continue;

            int instanceId = col.gameObject.GetInstanceID();

            if (hitOncePerEnemy && hitTargetIds.Contains(instanceId))
                continue;

            bool damaged = ApplyDamageToTarget(col.gameObject, calculatedDamage);
            if (damaged)
            {
                hitTargetIds.Add(instanceId);
                Debug.Log($"[Explosion Special] {col.name} に {calculatedDamage} の爆発ダメージ！");
            }
        }
    }

    private bool ApplyDamageToTarget(GameObject target, int damage)
    {
        if (target.TryGetComponent<TestEnemyHP>(out var testEnemyHP))
        {
            testEnemyHP.TakeDamage(damage);
            return true;
        }

        if (target.TryGetComponent<Enemy_02>(out var enemy02))
        {
            enemy02.TakeDamage(damage);
            return true;
        }

        if (target.TryGetComponent<Enemy_03>(out var enemy03))
        {
            enemy03.TakeDamage(damage);
            return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        if (allyStatus != null)
        {
            allyStatus.EndSpecial();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.9f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}