using UnityEngine;

public class Tank2ndBulletShot : MonoBehaviour
{
    [Header("バッシュプレハブ設定")]
    [SerializeField] private GameObject shieldBashPrefab;
    [SerializeField] private Transform firePoint;

    [Header("発射設定")]
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private float searchRange = 20f;
    [SerializeField] private bool faceNearestEnemy = true; // trueなら一番近い敵の方向へダッシュ、falseならfirePointの向きのまま

    [Header("敵の設定")]
    [SerializeField] private string enemyTag = "Enemy";

    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    private float CurrentFireInterval =>
        playerBuffStatus != null
            ? playerBuffStatus.GetAttackCooldown(fireInterval)
            : fireInterval;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    private void Shoot()
    {
        if (shieldBashPrefab == null)
            return;

        Transform origin = firePoint != null ? firePoint : transform;

        // 一番近い敵を探す
        GameObject nearestEnemy = FindNearestEnemy(origin.position);

        // 範囲内に敵がいなければ発動しない
        if (nearestEnemy == null)
            return;

        Quaternion spawnRotation = origin.rotation;

        if (faceNearestEnemy)
        {
            Vector3 direction = nearestEnemy.transform.position - origin.position;
            direction.y = 0f; // 水平方向にダッシュさせたい場合

            if (direction.sqrMagnitude > 0.0001f)
            {
                spawnRotation = Quaternion.LookRotation(direction.normalized);
            }
        }

        Instantiate(shieldBashPrefab, origin.position, spawnRotation);
    }

    private GameObject FindNearestEnemy(Vector3 fromPosition)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        GameObject nearestEnemy = null;
        float nearestDistance = searchRange;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector3.Distance(fromPosition, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }
}
