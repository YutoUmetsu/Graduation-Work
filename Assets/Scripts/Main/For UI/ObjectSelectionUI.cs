
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectSelectionUI : MonoBehaviour
{
    [Header("管理設定")]
    [SerializeField] private ObjectSelectionManager manager;

    [Header("UI設定")]
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Transform content;

    [Header("ボタン配置設定")]
    [SerializeField] private float buttonWidth = 100f;
    [SerializeField] private float buttonHeight = 100f;
    [SerializeField] private float buttonSpacing = 10f;

    // 初期配置位置
    [SerializeField] private Vector2 startPosition = new Vector2(0f, 0f);

    // オブジェクトとUIの対応表
    private Dictionary<SelectableObjectData, GameObject> buttonList =
        new Dictionary<SelectableObjectData, GameObject>();

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        var objects = manager.ObjectList;

        // 不要になったUIを削除
        List<SelectableObjectData> removeList =
            new List<SelectableObjectData>();

        foreach (var pair in buttonList)
        {
            if (pair.Key == null || !objects.Contains(pair.Key))
            {
                Destroy(pair.Value);
                removeList.Add(pair.Key);
            }
        }

        foreach (var obj in removeList)
        {
            buttonList.Remove(obj);
        }

        // 新しいオブジェクトのUIを追加
        foreach (var obj in objects)
        {
            if (!buttonList.ContainsKey(obj))
            {
                GameObject buttonObj =
                    Instantiate(buttonPrefab, content);

                // ボタンサイズと位置を設定
                RectTransform rect =
                    buttonObj.GetComponent<RectTransform>();

                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);

                rect.sizeDelta = new Vector2(
                    buttonWidth,
                    buttonHeight
                );

                // 既存のボタン数から配置位置を計算
                int index = buttonList.Count;

                float yPosition =
                  -index * (buttonHeight + buttonSpacing);

                rect.anchoredPosition =
                    new Vector2(
                        startPosition.x,
                        startPosition.y + yPosition
                    );

                // ボタンにオブジェクト情報を設定
                ObjectSelectionButton selectionButton =
                    buttonObj.GetComponent<ObjectSelectionButton>();

                selectionButton.SetObject(obj, manager);

                buttonList.Add(obj, buttonObj);
            }
        }

        // ボタン削除後も配置を詰め直す
        int currentIndex = 0;

        foreach (var button in buttonList.Values)
        {
            RectTransform rect =
                button.GetComponent<RectTransform>();

            rect.anchoredPosition = new Vector2(
                startPosition.x,
                startPosition.y -
                currentIndex * (buttonHeight + buttonSpacing)
            );

            currentIndex++;
        }
    }
}
