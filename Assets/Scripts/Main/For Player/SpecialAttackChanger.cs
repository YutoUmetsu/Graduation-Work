
using UnityEngine;

public class SpecialAttackChanger : MonoBehaviour
{
    [Header("変更対象")]
    [SerializeField] private AllyStatus allyStatus;

    [System.Serializable]
    public class SpecialAttackEntry
    {
        public string objectName;
        public GameObject specialAttackPrefab;
    }

    [Header("必殺技Prefab一覧")]
    [SerializeField]
    private SpecialAttackEntry[] specialAttackList;

    private string previousObjectName = "";

    private void Update()
    {
        // 選択中のオブジェクトを取得
        SelectableObjectData selected =
            ObjectSelectionManager.SelectedObject;

        // 選択されていない場合
        if (selected == null)
        {
            previousObjectName = "";
            return;
        }

        // 前回と同じオブジェクトなら何もしない
        if (selected.objectName == previousObjectName)
            return;

        previousObjectName = selected.objectName;

        // 名前が一致する必殺技を探す
        foreach (SpecialAttackEntry entry in specialAttackList)
        {
            if (entry.objectName == selected.objectName)
            {
                if (entry.specialAttackPrefab == null)
                {
                    Debug.LogWarning(
                        "必殺技Prefabが設定されていません：" +
                        entry.objectName
                    );
                    return;
                }

                // 必殺技Prefabを変更
                allyStatus.SetSpecialAttackPrefab(
                    entry.specialAttackPrefab
                );

                Debug.Log(
                    "必殺技を変更：" + selected.objectName
                );

                return;
            }
        }

        Debug.LogWarning(
            "対応する必殺技が見つかりません：" +
            selected.objectName
        );
    }
}
