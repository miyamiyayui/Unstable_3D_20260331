using UnityEngine;
using UnityEngine.InputSystem;

public class Mouse_Look : MonoBehaviour
{
    [Header("感度")]
    [SerializeField]
    private float mouseSensitivity = 0.1f;

    [Header("プレイヤー本体")]
    [SerializeField]
    private Transform playerBody;

    // Input System
    private PlayerInputActions inputActions;

    // マウス入力
    private Vector2 lookInput;

    // 上下視点制限用
    private float xRotation = 0f;

    private void Awake()
    {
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

    private void Start()
    {
        // マウスを画面中央固定
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Look();
    }

    /// <summary>
    /// マウス視点処理
    /// </summary>
    private void Look()
    {
        // マウス入力取得
        lookInput = inputActions.Player.Look.ReadValue<Vector2>();

        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // 上下視点
        xRotation -= mouseY;

        // 上下制限
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // カメラ上下回転
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // プレイヤー左右回転
        playerBody.Rotate(Vector3.up * mouseX);
    }
}