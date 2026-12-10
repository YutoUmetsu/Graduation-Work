using Unity.VisualScripting;
using UnityEngine;

public class PlayerBuffStatus : MonoBehaviour
{
    public const int MaxBuffLevel = 10;
    public const int MaxSurppoter = 6;

    [Header("バフレベル")]
    [SerializeField] private int hpLevel = 0;
    [SerializeField] private int damageLevel = 0;
    [SerializeField] private int moveSpeedLevel = 0;
    [SerializeField] private int attackCooldownLevel = 0;
    [SerializeField] private int specialCooldownLevel = 0;
    [SerializeField] private int expLevel = 0;
    [SerializeField] private int regenerationLevel = 0;
    [SerializeField] private int surppoterCount = 0;

    // 基本値
    private const int BaseMaxHp = 100;

    private const float BaseDamageMultiplier = 1.0f;
    private const float DamagePerLevel = 0.15f;

    private const float MoveSpeedPerLevel = 0.05f;

    private const float AttackCooldownPerLevel = 0.2f;
    private const float MinAttackCooldown = 0.5f;

    private const float BaseSpecialCooldown = 10.0f;
    private const float SpecialCooldownPerLevel = 3.0f;
    private const float MinSpecialCooldown = 1.0f;

    private const float ExpPerLevel = 0.05f;

    private const float RegenerationPerLevel = 0.005f;
    private const float RegenerationInterval = 5.0f;

    // レベル取得
    public int HpLevel => hpLevel;
    public int DamageLevel => damageLevel;
    public int MoveSpeedLevel => moveSpeedLevel;
    public int AttackCooldownLevel => attackCooldownLevel;
    public int SpecialCooldownLevel => specialCooldownLevel;
    public int ExpLevel => expLevel;
    public int RegenerationLevel => regenerationLevel;
    public int SurppoterCount => surppoterCount;

    /// <summary>
    /// バフを取得する
    /// </summary>
    public bool TryLevelUp(BuffType type)
    {
        if (GetBuffLevel(type) >= MaxBuffLevel)
            return false;

        switch (type)
        {
            case BuffType.MaxHP:
                hpLevel++;
                break;

            case BuffType.DamageUp:
                damageLevel++;
                break;

            case BuffType.MoveSpeed:
                moveSpeedLevel++;
                break;

            case BuffType.AttackCooldown:
                attackCooldownLevel++;
                break;

            case BuffType.SpecialCooldown:
                specialCooldownLevel++;
                break;

            case BuffType.ExpUp:
                expLevel++;
                break;

            case BuffType.Regeneration:
                regenerationLevel++;
                break;

            case BuffType.Object:
                if (GetBuffLevel(BuffType.Object) >= MaxSurppoter)
                    break;
                surppoterCount++;
                break;

            default:
                return false;
        }

        return true;
    }

    /// <summary>
    /// バフの取得回数を返す
    /// </summary>
    public int GetBuffLevel(BuffType type)
    {
        switch (type)
        {
            case BuffType.MaxHP:
                return hpLevel;

            case BuffType.DamageUp:
                return damageLevel;

            case BuffType.MoveSpeed:
                return moveSpeedLevel;

            case BuffType.AttackCooldown:
                return attackCooldownLevel;

            case BuffType.SpecialCooldown:
                return specialCooldownLevel;

            case BuffType.ExpUp:
                return expLevel;

            case BuffType.Regeneration:
                return regenerationLevel;

            case BuffType.Object:
                return surppoterCount;
        }

        return 0;
    }

    /// <summary>
    /// 最大HP
    /// 1回につき+100
    /// </summary>
    public int GetMaxHp()
    {
        return BaseMaxHp + hpLevel * 100;
    }

    /// <summary>
    /// 与ダメージ倍率
    /// 1回につき+15%
    /// </summary>
    public float GetDamageMultiplier()
    {
        return BaseDamageMultiplier +
               damageLevel * DamagePerLevel;
    }

    /// <summary>
    /// 移動速度倍率
    /// 1回につき+5%
    /// </summary>
    public float GetMoveSpeedMultiplier()
    {
        return 1.0f + moveSpeedLevel * MoveSpeedPerLevel;
    }

    /// <summary>
    /// 攻撃CT短縮量
    /// </summary>
    public float GetAttackCooldownReduction()
    {
        return attackCooldownLevel * AttackCooldownPerLevel;
    }

    /// <summary>
    /// 短縮後の攻撃CT
    /// </summary>
    public float GetAttackCooldown(float originalCooldown)
    {
        return Mathf.Max(
            MinAttackCooldown,
            originalCooldown - GetAttackCooldownReduction()
        );
    }

    /// <summary>
    /// 必殺CT
    /// 1回につき-3秒
    /// </summary>
    public float GetSpecialCooldown()
    {
        return Mathf.Max(
            MinSpecialCooldown,
            BaseSpecialCooldown -
            specialCooldownLevel * SpecialCooldownPerLevel
        );
    }

    /// <summary>
    /// 経験値倍率
    /// 1回につき+5%
    /// </summary>
    public float GetExpMultiplier()
    {
        return 1.0f + expLevel * ExpPerLevel;
    }

    /// <summary>
    /// リジェネ回復割合
    /// 1回につき最大HPの0.5%
    /// </summary>
    public float GetAutoRecoveryPercent()
    {
        return regenerationLevel * RegenerationPerLevel;
    }

    public float GetAutoRecoveryInterval()
    {
        return RegenerationInterval;
    }
}