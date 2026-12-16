using UnityEngine;
using System.Collections.Generic;

public class WhichSP : MonoBehaviour
{
    [Header("範囲・ダメージ設定")]
    [SerializeField] private float radius = 5.0f;       // 直径10m ＝ 半径5m
    [SerializeField] private int fixedDamage = 20;      // 固定20ダメージ
    [SerializeField] private float duration = 1.0f;     // オブジェクトの残存時間
    [SerializeField] private bool hitOncePerEnemy = true; // true: 同じ敵には1回だけヒット
    [SerializeField] private string enemyTag = "Enemy";

    private AllyStatus allyStatus;
    private readonly HashSet<int> hitTargetIds = new HashSet<int>();

    private void Start()
    {
        // 発動者から離れてその場に固定
        transform.SetParent(null);

        allyStatus = Object.FindFirstObjectByType<AllyStatus>();

        // 発生瞬間に範囲内の敵へダメージを実行
        ExecuteAreaAttack();

        // 一定時間後に破棄（破棄時にEndSpecialが呼ばれる）
        Destroy(gameObject, duration);
    }

    private void Update()
    {
        // 残存中に後から範囲へ入った敵にも1回ずつ当てたい場合
        if (hitOncePerEnemy)
        {
            ExecuteAreaAttack();
        }
    }

    private void ExecuteAreaAttack()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hitColliders)
        {
            if (!col.CompareTag(enemyTag))
                continue;

            int instanceId = col.gameObject.GetInstanceID();

            if (hitOncePerEnemy && hitTargetIds.Contains(instanceId))
                continue;

            bool damaged = ApplyDamageToTarget(col.gameObject, fixedDamage);
            if (damaged)
            {
                hitTargetIds.Add(instanceId);
                Debug.Log($"[Fixed Area Special] {col.name} に {fixedDamage} のダメージ！");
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
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
