
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("マウス移動設定")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float stopDistance = 0.1f;

    private float baseMoveSpeed;
    private Vector2 moveInput;

    private PlayerBuffStatus playerBuffStatus;

    // マウス移動用
    private Vector3 targetPosition;
    private bool isMouseMoving = false;

    public Vector2 MoveDirection { get; private set; }

    public float CurrentMoveSpeed => moveSpeed;

    private void Awake()
    {
        baseMoveSpeed = moveSpeed;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Start()
    {
        playerBuffStatus = GetComponent<PlayerBuffStatus>();
        RefreshMoveSpeed();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void Update()
    {
        RefreshMoveSpeed();

        // マウスクリック判定
        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            SetMouseTarget();
        }

        Vector3 moveDirection = Vector3.zero;

        // WASD入力を優先
        if (moveInput.sqrMagnitude > 0.01f)
        {
            moveDirection = new Vector3(
                moveInput.x,
                0,
                moveInput.y
            ).normalized;

            isMouseMoving = false;
        }
        // マウス移動
        else if (isMouseMoving)
        {
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0;

            if (direction.magnitude <= stopDistance)
            {
                isMouseMoving = false;
            }
            else
            {
                moveDirection = direction.normalized;
            }
        }

        // 移動方向を更新
        MoveDirection = new Vector2(
            moveDirection.x,
            moveDirection.z
        );

        // プレイヤー移動
        transform.position +=
            moveDirection * moveSpeed * Time.deltaTime;
    }

    /// <summary>
    /// マウスクリック地点を取得
    /// </summary>
    private void SetMouseTarget()
    {
        if (mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            targetPosition = hit.point;
            isMouseMoving = true;
        }
    }

    /// <summary>
    /// 移動速度バフを反映
    /// </summary>
    public void RefreshMoveSpeed()
    {
        if (playerBuffStatus == null)
            return;

        moveSpeed =
            baseMoveSpeed *
            playerBuffStatus.GetMoveSpeedMultiplier();
    }
}
