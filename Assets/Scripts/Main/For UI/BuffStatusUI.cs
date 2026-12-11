
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuffStatusUI : MonoBehaviour
{
    [System.Serializable]
    public class BuffIcon
    {
        public BuffType buffType;

        public Image icon;
        public TMP_Text levelText;

        [HideInInspector]
        public Color originalColor;
    }

    [Header("バフアイコン一覧")]
    [SerializeField]
    private BuffIcon[] buffIcons;

    [Header("バフ管理")]
    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    private void Awake()
    {
        // 元のアイコンの色を保存
        foreach (BuffIcon buff in buffIcons)
        {
            if (buff.icon != null)
            {
                buff.originalColor = buff.icon.color;
            }
        }
    }

    private void Start()
    {
        RefreshAll();
    }

    /// <summary>
    /// 全バフの表示を更新
    /// </summary>
    public void RefreshAll()
    {
        foreach (BuffIcon buff in buffIcons)
        {
            UpdateBuffIcon(buff);
        }
    }

    /// <summary>
    /// 指定したバフの表示を更新
    /// </summary>
    public void UpdateBuff(BuffType type)
    {
        foreach (BuffIcon buff in buffIcons)
        {
            if (buff.buffType == type)
            {
                UpdateBuffIcon(buff);
                return;
            }
        }
    }

    private void UpdateBuffIcon(BuffIcon buff)
    {
        if (playerBuffStatus == null)
            return;

        int level = playerBuffStatus.GetBuffLevel(buff.buffType);

        bool hasBuff = level > 0;

        // アイコンの色を変更
        if (buff.icon != null)
        {
            buff.icon.color = hasBuff
                ? buff.originalColor
                : Color.gray;
        }

        // レベル表示
        if (buff.levelText != null)
        {
            buff.levelText.gameObject.SetActive(hasBuff);

            if (hasBuff)
            {
                buff.levelText.text = level.ToString();
            }
        }
    }
}
