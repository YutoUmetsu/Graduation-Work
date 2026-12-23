using UnityEngine;
using UnityEngine.UIElements;

public class BulletShotArea : MonoBehaviour
{
    [Header("íeÇÃê›íË")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("î≠éÀê›íË")]
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float searchRange = 20f;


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

        if (timer >= fireInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        // íeÇê∂ê¨
        Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );
    }

}
