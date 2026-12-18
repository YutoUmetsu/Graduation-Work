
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

    private GameObject currentObject;
    private Action<GameObject> onObjectSelected;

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

        currentObject = null;
        onObjectSelected = null;

        nameText.text = buff.buffName;
        descriptionText.text = buff.description;

        button.interactable = true;
    }

    /// <summary>
    /// 仲間情報を設定
    /// </summary>
    public void SetupObject(
        GameObject target,
        string objectName,
        string description,
        Action<GameObject> callback)
    {
        currentBuff = null;
        onSelected = null;

        currentObject = target;
        onObjectSelected = callback;

        nameText.text = objectName;
        descriptionText.text = description;

        button.interactable = true;
    }

    private void SelectBuff()
    {
        button.interactable = false;

        if (currentBuff != null)
        {
            onSelected?.Invoke(currentBuff);
        }
        else if (currentObject != null)
        {
            onObjectSelected?.Invoke(currentObject);
        }
    }

    /// <summary>
    /// ボタンをクリア
    /// </summary>
    public void Clear()
    {
        currentBuff = null;
        onSelected = null;

        currentObject = null;
        onObjectSelected = null;

        button.interactable = false;
    }
}
