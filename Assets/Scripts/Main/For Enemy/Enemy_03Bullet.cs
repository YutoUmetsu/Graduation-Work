using UnityEngine;

public class Enemy_03Bullet : MonoBehaviour
{
    [SerializeField] private int AttackPow;

    private int baseAttackPow;
    private bool isInitialized;

    private void Start()
    {
        // ‰ŠúUŒ‚—Í‚ğ•Û‘¶
        baseAttackPow = AttackPow;
        isInitialized = true;

        // Œ»İ‚Ì“ïˆÕ“x‚ğ“K—p
        UpgradeDifficulty(
            EnemyDifficultyManager.StatMultiplier
        );

        Destroy(gameObject, 5f);
    }

    private void Update()
    {
        transform.position +=
            transform.forward * Time.deltaTime * 2;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHp playerHp =
                other.gameObject.GetComponent<PlayerHp>();

            if (playerHp != null)
            {
                playerHp.TakeDamage(AttackPow, gameObject);

                // Player‚É“Å‚ğ—^‚¦‚éˆ—
            }
        }
    }

    // “ïˆÕ“x‚É‚æ‚é’e‚ÌUŒ‚—Í‹­‰»
    public void UpgradeDifficulty(float multiplier)
    {
        if (!isInitialized)
            return;

        AttackPow = Mathf.CeilToInt(
            baseAttackPow * multiplier
        );
    }
}