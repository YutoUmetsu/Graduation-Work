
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

        // Texture2DÇ©ÇÁSpriteÇê∂ê¨
        if (obj.objectImage != null)
        {
            iconImage.sprite = Sprite.Create(
                obj.objectImage,
                new Rect(
                    0,
                    0,
                    obj.objectImage.width,
                    obj.objectImage.height
                ),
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
