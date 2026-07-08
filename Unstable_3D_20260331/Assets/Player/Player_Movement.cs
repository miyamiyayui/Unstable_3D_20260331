using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player_Movement : MonoBehaviour
{
    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("重力")]
    [SerializeField] private float gravity = -9.81f;

    // CharacterController
    private CharacterController controller;

    // Input System
    private PlayerInputActions inputActions;

    // 移動入力
    private Vector2 moveInput;

    // 重力用
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        GetInput();

        Move();
    }

    /// <summary>
    /// 入力取得
    /// </summary>
    private void GetInput()
    {
        moveInput =
            inputActions.Player.Move.ReadValue<Vector2>();
    }

    /// <summary>
    /// 移動処理
    /// </summary>
    private void Move()
    {
        // 視点方向基準移動
        Vector3 move =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        // 移動
        controller.Move(move * moveSpeed * Time.deltaTime);

        // 重力
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        // 接地
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }
}