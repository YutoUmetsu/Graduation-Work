using UnityEngine;

public enum BuffType
{
    MaxHP,
    DamageUp,
    MoveSpeed,
    AttackCooldown,
    SpecialCooldown,
    ExpUp,
    Regeneration
}

[CreateAssetMenu(fileName = "NewBuff", menuName = "Game/Buff")]
public class BuffData : ScriptableObject
{
    [Header("バフ情報")]
    public string buffName;

    [TextArea(2, 4)]
    public string description;

    [Header("バフの種類")]
    public BuffType buffType;
}