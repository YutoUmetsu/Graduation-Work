using System;
using UnityEngine;

public class PlayerEXP : MonoBehaviour
{
    [Header("レベル")]
    [SerializeField] private int level = 1;

    [Header("経験値")]
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int requiredExp = 100000;

    private PlayerBuffStatus playerBuffStatus;

    public int Level => level;
    public int CurrentExp => currentExp;
    public int RequiredExp => requiredExp;

    // レベルアップ通知
    public event Action OnLevelUp;

    private void Start()
    {
        playerBuffStatus = GetComponent<PlayerBuffStatus>();
    }

    public void AddExp(int amount)
    {
        float expMultiplier = 1.0f;

        if (playerBuffStatus != null)
        {
            expMultiplier =
                playerBuffStatus.GetExpMultiplier();
        }

        int increasedExp =
            Mathf.RoundToInt(amount * expMultiplier);

        currentExp += increasedExp;

        while (currentExp >= requiredExp)
        {
            currentExp -= requiredExp;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;

        requiredExp =
            Mathf.CeilToInt(requiredExp * 1.2f);

        Debug.Log("LEVEL UP!");

        OnLevelUp?.Invoke();
    }
}