using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 680.0f;
    [SerializeField] private float walkForce = 30.0f;
    [SerializeField] private float maxWalkSpeed = 2.0f;
    [SerializeField] private float tiltThreshold = 0.2f;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string clearSceneName = "ClearScene";

    private Rigidbody2D rigid2D;
    private Animator animator;
    private int moveInput;
    private bool jumpRequested;

    void Awake()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;

        if (Accelerometer.current != null && !Accelerometer.current.enabled)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
    }

    void Update()
    {
        float vy = rigid2D.linearVelocity.y;
        bool isGroundedVertical = Mathf.Abs(vy) < 0.015f;

        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        var touch = Touchscreen.current;

        // 1. 跳躍：滑鼠左鍵 或 Space 鍵
        bool mouseJump = mouse != null && mouse.leftButton.wasPressedThisFrame;
        bool keyJump = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
        bool touchJump = touch != null && touch.primaryTouch.press.isPressed;
        if ((mouseJump || keyJump || touchJump) && isGroundedVertical)
        {
            animator.SetTrigger("jumptrigger");
            jumpRequested = true;
        }

        // 2. 左右移動：優先用加速度計，沒有輸入時改用左右方向鍵
        moveInput = 0;
        var accel = Accelerometer.current;
        if (accel != null)
        {
            float accelX = accel.acceleration.ReadValue().x;
            if (accelX > tiltThreshold) moveInput = 1;
            if (accelX < -tiltThreshold) moveInput = -1;
        }

        if (moveInput == 0 && keyboard != null)
        {
            if (keyboard.rightArrowKey.isPressed) moveInput = 1;
            if (keyboard.leftArrowKey.isPressed) moveInput = -1;
        }

        // 3. 隨移動轉向
        if (moveInput != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * moveInput;
            transform.localScale = scale;
        }

        // 4. 根據角色速度調整動畫速度（空中維持 1.0f）
        float speedX = Mathf.Abs(rigid2D.linearVelocity.x);
        animator.speed = isGroundedVertical ? (speedX / 2.0f) : 1.0f;

        // 5. 跑出畫面就重新開始
        if (transform.position.y < -10.0f)
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }

    void FixedUpdate()
    {
        if (jumpRequested)
        {
            rigid2D.AddForce(Vector2.up * jumpForce);
            jumpRequested = false;
        }

        float speedX = Mathf.Abs(rigid2D.linearVelocity.x);
        if (moveInput != 0 && speedX < maxWalkSpeed)
        {
            rigid2D.AddForce(Vector2.right * moveInput * walkForce);
        }
    }

    // 抵達終點
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("終點");
        SceneManager.LoadScene(clearSceneName);
    }
}