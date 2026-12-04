using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class BuffButton : MonoBehaviour
{
    [Header("表示")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("ボタン")]
    [SerializeField] private Button button;

    private BuffData currentBuff;
    private Action<BuffData> onSelected;

    private void Awake()
    {
        button.onClick.AddListener(SelectBuff);
    }

    /// <summary>
    /// バフ情報を設定
    /// </summary>
    public void Setup(
        BuffData buff,
        Action<BuffData> callback)
    {
        currentBuff = buff;
        onSelected = callback;

        nameText.text = buff.buffName;
        descriptionText.text = buff.description;

        button.interactable = true;
    }

    private void SelectBuff()
    {
        if (currentBuff == null)
            return;

        button.interactable = false;

        onSelected?.Invoke(currentBuff);
    }

    public void Clear()
    {
        currentBuff = null;
        onSelected = null;

        button.interactable = false;
    }
}