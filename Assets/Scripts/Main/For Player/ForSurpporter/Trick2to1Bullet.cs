
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Trick2to1Bullet : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float maxDistance = 5f;

    [Header("生成・待機設定")]
    [SerializeField] private float waitTime = 2f;
    [SerializeField] private float orbitRadius = 1f;
    [SerializeField] private float orbitSpeed = 360f;

    [Header("サイズ設定")]
    [SerializeField] private float diameterIncrease = 0.5f;

    private Vector3 moveDirection;
    private float movedDistance = 0f;
    private bool isMoving = false;

    private GameObject playerPos;
    private Camera mainCamera;

    private float currentAngle = 0f;

    private void Start()
    {
        // プレイヤーとカメラを取得
        playerPos = GameObject.FindGameObjectWithTag("Player");
        mainCamera = Camera.main;

        if (playerPos == null || mainCamera == null)
        {
            Debug.LogError("PlayerまたはMain Cameraが見つかりません。");
            Destroy(gameObject);
            return;
        }

        StartCoroutine(WaitAndMove());
    }

    // 2秒待機してから移動開始
    private IEnumerator WaitAndMove()
    {
        yield return new WaitForSeconds(waitTime);

        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving)
        {
            OrbitAroundPlayer();
            return;
        }

        // 今回の移動量
        float moveAmount = speed * Time.deltaTime;

        // 残りの移動距離を超えないようにする
        moveAmount = Mathf.Min(
            moveAmount,
            maxDistance - movedDistance
        );

        // 火球を移動
        transform.position += moveDirection * moveAmount;

        movedDistance += moveAmount;

        // 移動時間に応じてサイズを拡大
        float moveTime = moveAmount / speed;
        float sizeIncrease = diameterIncrease * moveTime;

        transform.localScale +=
            new Vector3(sizeIncrease, sizeIncrease, sizeIncrease);

        // 5m移動したら消滅
        if (movedDistance >= maxDistance)
        {
            Destroy(gameObject);
        }
    }


    // プレイヤーの周囲でマウス方向に火球を待機させる
    private void OrbitAroundPlayer()
    {
        if (Mouse.current == null)
            return;

        // マウス座標を取得
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        // マウス位置からRayを飛ばす
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        // プレイヤーの高さに平面を設定
        Plane plane = new Plane(
            Vector3.up,
            playerPos.transform.position
        );

        if (!plane.Raycast(ray, out float distance))
            return;

        // マウスのワールド座標を取得
        Vector3 mouseWorldPos = ray.GetPoint(distance);

        // プレイヤーからマウスへの方向を取得
        Vector3 direction =
            mouseWorldPos - playerPos.transform.position;

        // Y方向の移動を無効化
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        // 方向を正規化
        direction.Normalize();

        // プレイヤーから一定距離離れた位置に配置
        transform.position =
            playerPos.transform.position + direction * orbitRadius;

        // 発射方向を保存
        moveDirection = direction;
    }

}
