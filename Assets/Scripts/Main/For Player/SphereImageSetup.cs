
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class SphereImageSetup : MonoBehaviour
{
    [Header("イラストのサイズ")]
    [SerializeField]
    private Vector2 imageSize = new Vector2(1f, 1f);

    [Header("球体へのめり込み量")]
    [SerializeField]
    private float penetrationDepth = 0.05f;

    [Header("イラストの回転")]
    [SerializeField]
    private float imageRotation = 0f;

    private SphereCollider sphere;
    private SpriteRenderer spriteRenderer;
    private GameObject imageObject;
    private Texture2D currentTexture;

    private void Awake()
    {
        sphere = GetComponent<SphereCollider>();

        // Sphereの見た目を非表示
        MeshRenderer mesh = GetComponent<MeshRenderer>();

        if (mesh != null)
        {
            mesh.enabled = false;
        }

        // イラスト表示用オブジェクトを生成
        imageObject = new GameObject("ImageObject");
        imageObject.transform.SetParent(transform, false);

        spriteRenderer =
            imageObject.AddComponent<SpriteRenderer>();
    }

    private void Update()
    {
        UpdateImageDirection();
    }

    // マウスの位置によって画像を反転
    private void UpdateImageDirection()
    {
        if (Mouse.current == null || Camera.main == null)
            return;

        // マウスのスクリーン座標
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        // Sphereのスクリーン座標
        Vector3 sphereScreenPosition =
            Camera.main.WorldToScreenPoint(transform.position);

        // 左右判定
        bool mouseRight =
            mousePosition.x > sphereScreenPosition.x;

        // 右なら反転、左なら通常
        spriteRenderer.flipX = mouseRight;
    }

    // enumで画像を指定して変更
    public void SetImage(
        ObjectImageType imageType = ObjectImageType.Default)
    {
        if (ObjectSelectionManager.SelectedObject == null)
            return;

        Texture2D texture =
            ObjectSelectionManager.SelectedObject.GetImage(imageType);

        if (texture == null)
        {
            Debug.LogWarning(
                "指定された画像が登録されていません：" + imageType
            );
            return;
        }

        // 同じ画像なら変更しない
        if (currentTexture == texture)
            return;

        currentTexture = texture;

        spriteRenderer.sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );

        UpdateImagePosition();
    }

    // イラストの配置を調整
    private void UpdateImagePosition()
    {
        float depth = Mathf.Clamp(
            penetrationDepth, 0f, sphere.radius
        );

        Vector3 center = sphere.center;

        imageObject.transform.localPosition =
            center + Vector3.up * (sphere.radius - depth);

        imageObject.transform.localRotation =
            Quaternion.Euler(90f, imageRotation, 0f);

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        imageObject.transform.localScale = new Vector3(
            imageSize.x / spriteSize.x,
            imageSize.y / spriteSize.y,
            1f
        );
    }
}
