using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AllySpecialGauge : MonoBehaviour
{
    [Header("ゲージ")]
    [SerializeField] private Slider gaugeSlider;

    [Header("表示")]
    [SerializeField] private TMP_Text statusText;

    [Header("ゲージ設定")]
    [SerializeField] private int maxGauge = 100;
    [SerializeField] private float chargePerSecond = 10.0f;

    [Header("共通バフ管理")]
    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    private const float BaseSpecialCooldown = 10.0f;

    private int currentGauge = 0;
    private float cooldownTimer = 0.0f;
    private float chargeAccumulator = 0.0f;

    public int CurrentGauge => currentGauge;
    public int MaxGauge => maxGauge;

    private void Start()
    {
        currentGauge = 0;
        cooldownTimer = 0.0f;
        chargeAccumulator = 0.0f;

        gaugeSlider.minValue = 0;
        gaugeSlider.maxValue = maxGauge;
        gaugeSlider.value = currentGauge;

        statusText.text = "";
    }

    private void Update()
    {
        if (cooldownTimer > 0.0f)
        {
            cooldownTimer -= Time.deltaTime;

            cooldownTimer = Mathf.Max(0.0f, cooldownTimer);

            statusText.text = cooldownTimer.ToString("F1");

            return;
        }

        if (!IsMax())
        {
            chargeAccumulator +=
                chargePerSecond * Time.deltaTime;

            if (chargeAccumulator >= 1.0f)
            {
                int addAmount =
                    Mathf.FloorToInt(chargeAccumulator);

                IncreaseGauge(addAmount);

                chargeAccumulator -= addAmount;
            }
        }

        if (IsMax())
        {
            statusText.text = "OK!(Push X to SPAct)";
        }
        else
        {
            statusText.text = "SP Charging...";
        }
    }

    public void IncreaseGauge(int amount)
    {
        currentGauge =
            Mathf.Min(maxGauge, currentGauge + amount);

        gaugeSlider.value = currentGauge;
    }

    public void DecreaseGauge(int amount)
    {
        currentGauge =
            Mathf.Max(0, currentGauge - amount);

        gaugeSlider.value = currentGauge;
    }

    /// <summary>
    /// 必殺技を使用したとき
    /// </summary>
    public void ResetGauge()
    {
        currentGauge = 0;
        chargeAccumulator = 0.0f;

        gaugeSlider.value = currentGauge;

        // 共通バフから必殺CTを取得
        float cooldown = BaseSpecialCooldown;

        if (playerBuffStatus != null)
        {
            cooldown =
                playerBuffStatus.GetSpecialCooldown();
        }

        cooldownTimer = cooldown;
    }

    public bool IsMax()
    {
        return currentGauge >= maxGauge;
    }

    public bool CanUseSpecial()
    {
        return cooldownTimer <= 0.0f && IsMax();
    }
}