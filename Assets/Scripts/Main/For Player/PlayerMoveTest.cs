using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private float baseMoveSpeed;

    private Vector2 moveInput;

    private PlayerBuffStatus playerBuffStatus;

    public Vector2 MoveDirection { get; private set; }

    public float CurrentMoveSpeed => moveSpeed;

    private void Awake()
    {
        baseMoveSpeed = moveSpeed;
    }

    private void Start()
    {
        playerBuffStatus = GetComponent<PlayerBuffStatus>();
        RefreshMoveSpeed();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        MoveDirection = moveInput.normalized;
    }

    private void Update()
    {
        RefreshMoveSpeed();

        Vector3 move =
            new Vector3(moveInput.x, 0, moveInput.y);

        transform.position +=
            move * moveSpeed * Time.deltaTime;
    }

    /// <summary>
    /// ˆÚ“®‘¬“xƒoƒt‚ð”½‰f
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