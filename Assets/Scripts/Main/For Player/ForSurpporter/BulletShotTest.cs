using UnityEngine;
using UnityEngine.InputSystem;

public class BulletShotTest : MonoBehaviour
{
    [Header("弾の設定")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("発射設定")]
    [SerializeField] private float fireInterval = 1f;

    [Header("プレイヤーのバフ")]
    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    private float CurrentFireInterval =>
        playerBuffStatus != null
            ? playerBuffStatus.GetAttackCooldown(fireInterval)
            : fireInterval;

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
        Camera cam = Camera.main;

        if (cam == null || firePoint == null)
        {
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        // マウス位置を取得
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        // マウス位置からRayを飛ばす
        Ray ray = cam.ScreenPointToRay(mousePosition);

        // 地面（Y = 0）との交点を取得
        Plane groundPlane = new Plane(
            Vector3.up,
            Vector3.zero
        );

        if (!groundPlane.Raycast(ray, out float distance))
        {
            return;
        }

        // マウス位置のワールド座標
        Vector3 targetPosition = ray.GetPoint(distance);

        // 発射地点からマウスへの方向
        Vector3 direction =
            targetPosition - firePoint.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        direction.Normalize();

        // 弾の向きを設定
        Quaternion rotation =
            Quaternion.LookRotation(direction);

        // 弾を生成
        Instantiate(
            bulletPrefab,
            firePoint.position,
            rotation
        );
    }
}