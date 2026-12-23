
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelectionButton : MonoBehaviour
{
    [Header("UIê›íË")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    private SelectableObjectData targetObject;
    private ObjectSelectionManager manager;

    public void SetObject(
        SelectableObjectData obj,
        ObjectSelectionManager selectionManager)
    {
        targetObject = obj;
        manager = selectionManager;

        Texture2D texture =
        obj.GetImage(ObjectImageType.Default);

        if (texture != null)
        {
            iconImage.sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
        }

        // ÉNÉäÉbÉNèàóù
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        manager.SelectObject(targetObject);
    }
}
