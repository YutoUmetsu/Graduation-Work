
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShotTrick2nd : MonoBehaviour
{
    [Header("弾の設定")]
    [SerializeField] private GameObject bulletPrefab1;
    [SerializeField] private GameObject bulletPrefab2;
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

    // 発射処理
    void Shoot()
    {
        GameObject[] bulletPrefabs =
        {
            bulletPrefab1,
            bulletPrefab2,
            bulletPrefab3
        };

        GameObject selectedBullet =
            bulletPrefabs[Random.Range(0, bulletPrefabs.Length)];

        if (selectedBullet == null)
        {
            return;
        }

        // 弾1・弾2：マウス方向へ発射
        if (selectedBullet == bulletPrefabs[0] ||
            selectedBullet == bulletPrefabs[1])
        {
            Vector3 direction = GetMouseDirection();

            if (direction == Vector3.zero)
            {
                return;
            }

            Quaternion rotation =
                Quaternion.LookRotation(direction);

            Instantiate(
                selectedBullet,
                firePoint.position,
                rotation
            );
        }

        // 弾3：範囲内の敵の位置に生成
        else if (selectedBullet == bulletPrefabs[2])
        {
            SearchEnemy();

            for (int i = 0; i < enemyList.Count; i++)
            {
                if (enemyList[i] == null)
                {
                    continue;
                }

                Instantiate(
                    selectedBullet,
                    enemyList[i].transform.position,
                    Quaternion.identity
                );
            }
        }
    }

    // マウス方向を取得
    Vector3 GetMouseDirection()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return Vector3.zero;
        }

        // マウスのスクリーン座標
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        // カメラからRayを飛ばす
        Ray ray =
            Camera.main.ScreenPointToRay(mousePosition);

        // 発射地点の高さにある水平面
        Plane plane =
            new Plane(Vector3.up, firePoint.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition =
                ray.GetPoint(distance);

            Vector3 direction =
                mouseWorldPosition - firePoint.position;

            direction.y = 0f;

            return direction.normalized;
        }

        return Vector3.zero;
    }

    // 範囲内の敵を検索する関数
    public void SearchEnemy()
    {
        enemyList.Clear();

        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag(enemyTag);

        foreach (GameObject enemy in enemies)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    enemy.transform.position
                );

            if (distance <= searchRadius)
            {
                enemyList.Add(enemy);
            }
        }

        Debug.Log("サーチした敵の数：" + enemyList.Count);
    }
}

