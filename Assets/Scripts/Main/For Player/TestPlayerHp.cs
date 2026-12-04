using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHp : MonoBehaviour
{
    [SerializeField] private int Hp;
    [SerializeField] private int MaxHp = 100;

    [Header("シーン遷移設定")]
    [SerializeField] private string gameOverSceneName = "GameOver";

    private int currentShield = 0;

    private PlayerBuffStatus playerBuffStatus;

    private float autoRecoveryTimer = 0.0f;

    public int CurrentHp => Hp;
    public int MaxHP => MaxHp;
    public int CurrentShield => currentShield;

    public event Action<int, GameObject> Damaged;

    public Trick1stShot trick1stShot;

    private void Start()
    {
        playerBuffStatus = GetComponent<PlayerBuffStatus>();

        if (playerBuffStatus != null)
        {
            MaxHp = playerBuffStatus.GetMaxHp();
        }

        Hp = MaxHp;

        autoRecoveryTimer = 5.0f;
    }

    private void Update()
    {
        HpCheck();
        AutoRecovery();
    }

    private void HpCheck()
    {
        if (Hp <= 0)
        {
            Hp = 0;

            Debug.Log("プレイヤーが倒れた！");

            if (!string.IsNullOrEmpty(gameOverSceneName))
            {
                SceneManager.LoadScene(gameOverSceneName);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    public void AddShield(int amount)
    {
        currentShield += amount;
    }

    public void ClearShield()
    {
        currentShield = 0;
    }

    public void TakeDamage(int Edamage, GameObject attacker)
    {
        int remainingDamage = Edamage;

        if (currentShield > 0)
        {
            if (currentShield >= remainingDamage)
            {
                currentShield -= remainingDamage;
                return;
            }
            else
            {
                remainingDamage -= currentShield;
                currentShield = 0;
            }
        }

        Hp -= remainingDamage;

        if (trick1stShot != null)
        {
            trick1stShot.OnDamaged(attacker);
        }

        Damaged?.Invoke(remainingDamage, attacker);

        Hp = Mathf.Max(0, Hp);
    }

    public void Heal(int amount)
    {
        Hp = Mathf.Min(Hp + amount, MaxHp);
    }

    /// <summary>
    /// 最大HPバフを適用
    /// </summary>
    public void ApplyHpBuff()
    {
        if (playerBuffStatus == null)
            return;

        int newMaxHp = playerBuffStatus.GetMaxHp();

        int difference = newMaxHp - MaxHp;

        if (difference <= 0)
            return;

        MaxHp = newMaxHp;

        // 最大HP増加分だけ現在HPも回復
        Heal(difference);
    }

    /// <summary>
    /// リジェネ
    /// </summary>
    private void AutoRecovery()
    {
        if (playerBuffStatus == null)
            return;

        float recoveryPercent =
            playerBuffStatus.GetAutoRecoveryPercent();

        if (recoveryPercent <= 0.0f)
            return;

        autoRecoveryTimer -= Time.deltaTime;

        if (autoRecoveryTimer > 0.0f)
            return;

        int recoveryAmount =
            Mathf.CeilToInt(MaxHp * recoveryPercent);

        Heal(recoveryAmount);

        autoRecoveryTimer =
            playerBuffStatus.GetAutoRecoveryInterval();
    }
}