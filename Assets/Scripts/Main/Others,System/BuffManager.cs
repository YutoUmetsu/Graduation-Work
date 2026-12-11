using UnityEngine;
using System.Collections.Generic;

public class BuffManager : MonoBehaviour
{
    [Header("バフ一覧")]
    [SerializeField]
    private List<BuffData> buffList = new List<BuffData>();

    [Header("バフ選択画面")]
    [SerializeField]
    private GameObject buffPanel;

    [Header("選択ボタン")]
    [SerializeField]
    private BuffButton[] buffButtons = new BuffButton[3];

    [Header("プレイヤー")]
    [SerializeField]
    private PlayerEXP playerEXP;

    [SerializeField]
    private PlayerBuffStatus playerBuffStatus;

    [SerializeField]
    private PlayerHp playerHp;

    [SerializeField]
    private PlayerMove playerMove;

    [SerializeField]
    private BuffStatusUI buffStatusUI;

    // 選択中か
    private bool isSelecting = false;

    // 未処理のレベルアップ回数
    private int pendingLevelUps = 0;

    // 元の時間倍率
    private float previousTimeScale = 1.0f;

    //
    public int damegeUpPoint;

    [System.Serializable]
    public class SceneObjectUnlockEntry
    {
        public string objectId;
        public GameObject targetObject;

        [HideInInspector]
        public bool isUnlocked;
    }

    [SerializeField]
    private List<SceneObjectUnlockEntry> sceneObjectUnlocks = new List<SceneObjectUnlockEntry>();

    private void Awake()
    {
        buffPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerEXP != null)
        {
            playerEXP.OnLevelUp += OnLevelUp;
        }
    }

    private void Start()
    {
        if (playerEXP != null)
        {
            // OnEnableより後に参照設定された場合にも対応
            playerEXP.OnLevelUp -= OnLevelUp;
            playerEXP.OnLevelUp += OnLevelUp;
        }
        damegeUpPoint = 0;
    }

    private void OnDisable()
    {
        if (playerEXP != null)
        {
            playerEXP.OnLevelUp -= OnLevelUp;
        }
    }

    /// <summary>
    /// レベルアップしたとき
    /// </summary>
    private void OnLevelUp()
    {
        pendingLevelUps++;

        // すでに選択中なら次回分として待機
        if (isSelecting)
            return;

        // ゲーム停止
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0.0f;

        isSelecting = true;

        ShowNextSelection();
    }

    /// <summary>
    /// 次の選択画面を表示
    /// </summary>
    private void ShowNextSelection()
    {
        if (pendingLevelUps <= 0)
        {
            FinishSelection();
            return;
        }

        pendingLevelUps--;

        // 最大レベルではないバフだけを抽選対象にする
        List<BuffData> candidates =
            new List<BuffData>();

        foreach (BuffData buff in buffList)
        {
            if (buff == null)
                continue;

            if (playerBuffStatus.GetBuffLevel(buff.buffType)
                >= PlayerBuffStatus.MaxBuffLevel)
            {
                continue;
            }

            candidates.Add(buff);
            Debug.Log(buff);
        }

        // 取得できるバフがない場合
        if (candidates.Count == 0)
        {
            Debug.Log("取得できるバフがありません。");

            // 残りのレベルアップも処理
            ShowNextSelection();

            return;
        }

        // ランダムに並べ替える
        for (int i = 0; i < candidates.Count; i++)
        {
            int randomIndex =
                Random.Range(i, candidates.Count);

            BuffData temp = candidates[i];

            candidates[i] = candidates[randomIndex];

            candidates[randomIndex] = temp;
        }

        buffPanel.SetActive(true);

        // 最大3個まで表示
        int displayCount =
            Mathf.Min(3, candidates.Count);

        for (int i = 0; i < buffButtons.Length; i++)
        {
            if (i < displayCount)
            {
                buffButtons[i].gameObject.SetActive(true);

                buffButtons[i].Setup(
                    candidates[i],
                    SelectBuff
                );
            }
            else
            {
                buffButtons[i].Clear();
                buffButtons[i].gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// バフを選択したとき
    /// </summary>
    private void SelectBuff(BuffData buff)
    {
        if (!isSelecting)
            return;

        // バフレベルを上げる
        bool success =
            playerBuffStatus.TryLevelUp(buff.buffType);

        if (!success)
            return;

        // バフ所持状況UIを更新
        buffStatusUI.UpdateBuff(buff.buffType);

        Debug.Log("バフ取得：" + buff.buffName);

        // HPバフ
        if (buff.buffType == BuffType.MaxHP)
        {
            playerHp.ApplyHpBuff();
        }

        // 移動速度バフ
        if (buff.buffType == BuffType.MoveSpeed)
        {
            playerMove.RefreshMoveSpeed();
        }

        if (buff.buffType == BuffType.DamageUp)
        {
            damegeUpPoint += 15;
        }

        //サポーター取得バフ
        if (buff.buffType == BuffType.Object)
        {
            if (!TryActivateRandomObjectA(buff))
                return;
        }
        /*else
        {
            if (!playerBuffStatus.TryLevelUp(buff.buffType))
                return;
        }*/

        // 選択画面を閉じる
        buffPanel.SetActive(false);

        // 次のレベルアップが残っている場合
        if (pendingLevelUps > 0)
        {
            ShowNextSelection();
            return;
        }

        // 全て終了
        FinishSelection();
    }

    /// <summary>
    /// 選択終了・ゲーム再開
    /// </summary>
    private void FinishSelection()
    {
        buffPanel.SetActive(false);

        isSelecting = false;

        Time.timeScale = previousTimeScale;
    }

    private bool TryActivateRandomObjectA(BuffData buff)
    {
        // 同じIDで、まだ解放されていないオブジェクトを取得
        List<SceneObjectUnlockEntry> candidates =
            sceneObjectUnlocks.FindAll(x =>
                x.objectId == buff.objectId &&
                x.targetObject != null &&
                !x.isUnlocked
            );

        // 解放できるオブジェクトがない
        if (candidates.Count == 0)
        {
            Debug.LogWarning("解放できるオブジェクトがありません");
            return false;
        }

        // ランダムに1つ選ぶ
        int index = Random.Range(0, candidates.Count);

        SceneObjectUnlockEntry selected = candidates[index];

        // オブジェクトを有効化
        selected.targetObject.SetActive(true);

        // 解放済みにする
        selected.isUnlocked = true;

        Debug.Log("オブジェクトを解放しました：" +
                  selected.targetObject.name);

        return true;
    }
}