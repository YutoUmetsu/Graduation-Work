
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class SphereImageSetup : MonoBehaviour
{
    [Header("初期イラスト")]
    [SerializeField] private Sprite image;

    [Header("イラストのサイズ")]
    [SerializeField]
    private Vector2 imageSize =
        new Vector2(1f, 1f);

    [Header("球体へのめり込み量")]
    [SerializeField] private float penetrationDepth = 0.05f;

    [Header("イラストの回転")]
    [SerializeField] private float imageRotation = 0f;

    [Header("監視設定")]
    [SerializeField] private float checkInterval = 0.2f;

    private float timer;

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

        // 初期イラストを設定
        SetImage();
    }

    // イラストを変更する関数
    public void SetImage()
    {
        if (ObjectSelectionManager.SelectedObject == null)
            return;

        Texture2D texture =
            ObjectSelectionManager.SelectedObject.objectImage;

        if (texture == null)
            return;

        // 同じ画像なら何もしない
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

