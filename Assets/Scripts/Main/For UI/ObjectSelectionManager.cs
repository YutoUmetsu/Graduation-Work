
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectSelectionManager : MonoBehaviour
{
    // 現在選択されているオブジェクト
    public static SelectableObjectData SelectedObject { get; private set; }

    // 選択対象の一覧
    private List<SelectableObjectData> objectList =
        new List<SelectableObjectData>();

    public IReadOnlyList<SelectableObjectData> ObjectList => objectList;

    [Header("監視設定")]
    [SerializeField] private float checkInterval = 0.2f;

    private float timer;

    [SerializeField]
    private SphereImageSetup sphereImageSetup;

    private void Start()
    {
        UpdateObjectList();

        if (objectList.Count > 0)
        {
            SelectObject(objectList[0]);
        }
        else
        {
            Debug.LogWarning("選択可能なオブジェクトがありません。");
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= checkInterval)
        {
            timer = 0f;
            UpdateObjectList();
        }

        KeyboardSelect();
    }

    // オブジェクト一覧を更新
    private void UpdateObjectList()
    {
        // 非Activeのオブジェクトも含めて検索
        SelectableObjectData[] objects =
            FindObjectsByType<SelectableObjectData>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        // 非Activeまたは削除されたオブジェクトを削除
        objectList.RemoveAll(obj =>
            obj == null || !obj.gameObject.activeInHierarchy);

        // Activeになったオブジェクトを追加
        foreach (var obj in objects)
        {
            if (obj.gameObject.activeInHierarchy &&
                !objectList.Contains(obj))
            {
                objectList.Add(obj);
            }
        }

        // 選択中のオブジェクトが非Activeなら選択解除
        if (SelectedObject != null &&
            !SelectedObject.gameObject.activeInHierarchy)
        {
            ClearSelection();
        }
        // 選択されていない場合、Activeになったオブジェクトを選択
        if (SelectedObject == null && objectList.Count > 0)
        {
            SelectObject(objectList[0]);
        }
    }

    // キーボードによる選択
    private void KeyboardSelect()
    {
        // キーボードが接続されていない場合
        if (Keyboard.current == null)
            return;

        // 1キー：リストの1つ上
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        // 2キー：リストの1つ下
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            MoveSelection(1);
        }
    }


    // 選択位置を変更
    private void MoveSelection(int direction)
    {
        if (objectList.Count == 0)
            return;

        int currentIndex = objectList.IndexOf(SelectedObject);

        // 何も選択されていない場合
        if (currentIndex == -1)
        {
            currentIndex = direction < 0
                ? objectList.Count - 1
                : 0;
        }
        else
        {
            currentIndex += direction;

            // リストの範囲外ならループ
            if (currentIndex < 0)
                currentIndex = objectList.Count - 1;

            if (currentIndex >= objectList.Count)
                currentIndex = 0;
        }

        SelectObject(objectList[currentIndex]);
    }

    // オブジェクトを選択
    public void SelectObject(SelectableObjectData obj)
    {
        if (obj == null || !obj.gameObject.activeInHierarchy)
            return;

        SelectedObject = obj;

        // 選択変更時はデフォルト画像に戻す
        if (sphereImageSetup != null)
        {
            sphereImageSetup.SetImage(ObjectImageType.Default);
        }

        Debug.Log("選択されたオブジェクト：" + obj.objectName);
    }

    // 選択解除
    public void ClearSelection()
    {
        SelectedObject = null;
    }
}
