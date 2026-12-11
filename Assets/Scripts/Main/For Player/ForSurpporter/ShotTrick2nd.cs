using System.Collections.Generic;
using UnityEngine;

public class ShotTrick2nd : MonoBehaviour
{
    [Header("弾の設定")]
    [SerializeField] private GameObject bulletPrefab1;
    [SerializeField]private GameObject bulletPrefab2;
    [SerializeField] private GameObject bulletPrefab3;
    [SerializeField] private Transform firePoint;

    [Header("発射設定")]
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float searchRange = 20f;

    [Header("敵の設定")]
    [SerializeField] private string enemyTag = "Enemy";

    [Header("サーチ設定")]
    [SerializeField] private float searchRadius = 3f;

    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    private float CurrentFireInterval =>
        playerBuffStatus != null
            ? playerBuffStatus.GetAttackCooldown(fireInterval)
            : fireInterval;
    // 検索した敵を保存するList
    public List<GameObject> enemyList = new List<GameObject>();

    private float timer;


    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= CurrentFireInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        // 一番近い敵を探す
        GameObject nearestEnemy = FindNearestEnemy();

        // 敵がいなければ撃たない
        if (nearestEnemy == null)
        {
            return;
        }

        GameObject[] bulletPrefabs = { bulletPrefab1, bulletPrefab2, bulletPrefab3 };

        GameObject selectedBullet =
            bulletPrefabs[Random.Range(0, bulletPrefabs.Length)];

        if (selectedBullet == null)
        {
            return;
        }

        if (selectedBullet == bulletPrefabs[0] || selectedBullet == bulletPrefabs[1])
        {
            // 発射地点から敵への方向を計算
            Vector3 direction =
                nearestEnemy.transform.position - firePoint.position;

            // 弾の向きを敵の方向にする
            Quaternion rotation =
                Quaternion.LookRotation(direction);

            // 弾を生成
            Instantiate(
               selectedBullet,
               firePoint.position,
               rotation
            );
        }
        else if (selectedBullet == bulletPrefabs[2])
        {
            SearchEnemy();
            for (int i = 0; i < enemyList.Count; i++)
            {
                // 弾を生成
                Instantiate(
                   selectedBullet,
                   enemyList[i].transform.position,
                   Quaternion.identity
                );
            }

        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag(enemyTag);

        GameObject nearestEnemy = null;

        float nearestDistance = searchRange;

        foreach (GameObject enemy in enemies)
        {
            float distance =
                Vector3.Distance(
                    firePoint.position,
                    enemy.transform.position
                );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    // 敵を検索する関数
    public void SearchEnemy()
    {
        // Listを初期化
        enemyList.Clear();

        // シーン内のEnemyタグを持つオブジェクトを取得
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        // 敵を1体ずつ確認
        foreach (GameObject enemy in enemies)
        {
            // プレイヤーとの距離を計算
            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            // 半径3m以内ならListに追加
            if (distance <= searchRadius)
            {
                enemyList.Add(enemy);
            }
        }

        Debug.Log("サーチした敵の数：" + enemyList.Count);
    }
}
