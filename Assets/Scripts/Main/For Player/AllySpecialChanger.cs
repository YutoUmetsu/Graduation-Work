using UnityEngine;

public class AllySpecialChanger : MonoBehaviour
{
    [Header("対象")]
    [SerializeField] private AllyStatus targetAllyStatus;

    [Header("このスクリプトで登録する必殺技プレハブ")]
    [SerializeField] private GameObject nextSpecialAttackPrefab;

    private void Awake()
    {
        if (targetAllyStatus == null)
        {
            targetAllyStatus = GetComponent<AllyStatus>();
        }

        if (targetAllyStatus == null)
        {
            targetAllyStatus = Object.FindFirstObjectByType<AllyStatus>();
        }
    }

    /// <summary>
    /// 登録されているプレハブへ必殺技を変更する命令
    /// </summary>
    public void ChangeSpecial()
    {
        if (targetAllyStatus == null)
        {
            Debug.LogWarning("[AllySpecialChanger] AllyStatus が見つかりません。");
            return;
        }

        if (nextSpecialAttackPrefab == null)
        {
            Debug.LogWarning("[AllySpecialChanger] 変更先の必殺技プレハブが登録されていません。");
            return;
        }

        targetAllyStatus.SetSpecialAttackPrefab(nextSpecialAttackPrefab);
    }
}
