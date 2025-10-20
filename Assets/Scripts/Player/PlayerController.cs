using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("=== MOVEMENT SETTINGS ===")]
    public float speed = 8f;
    public float jumpForce = 7f; // Уменьшили силу прыжка
    public float sprintMultiplier = 1.5f;
    public float maxVelocity = 10f; // Максимальная скорость

    [Header("=== GROUND DETECTION ===")]
    public LayerMask groundLayer = 1;
    public float groundCheckDistance = 0.2f;
    public Transform groundCheckPoint;

    [Header("=== INPUT SYSTEM ===")]
    public InputActionAsset inputActions;

    [Header("=== REFERENCES ===")]
    public Text scoreText;
    public Text timerText;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public AudioClip coinSound;
    public AudioClip jumpSound;

    // Input Actions
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;

    private Rigidbody rb;
    private AudioSource audioSource;
    private int score = 0;
    private int totalCoins;
    private float gameTime = 0f;
    private bool isGameActive = true;
    private bool isGrounded;

    // Input values
    private Vector2 moveInput;
    private bool jumpPressed;
    private bool sprintPressed;
    private bool canJump = true;

    void Start()
    {
        InitializeComponents();
        SetupInputSystem();

        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        totalCoins = coins.Length;
        UpdateScoreText();
    }

    void InitializeComponents()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        // Настройка Rigidbody для лучшего контроля
        if (rb != null)
        {
            rb.linearDamping = 1f; // Добавляем сопротивление для остановки
            rb.angularDamping = 0.5f;
            rb.constraints = RigidbodyConstraints.FreezeRotation; // Важно!
        }

        if (groundCheckPoint == null)
        {
            GameObject checkPoint = new GameObject("GroundCheck");
            checkPoint.transform.SetParent(transform);
            checkPoint.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheckPoint = checkPoint.transform;
        }

        if (inputActions == null)
        {
            InputActionAsset[] allAssets = Resources.FindObjectsOfTypeAll<InputActionAsset>();
            if (allAssets.Length > 0) inputActions = allAssets[0];
        }
    }

    void SetupInputSystem()
    {
        if (inputActions == null)
        {
            CreateFallbackInputActions();
            return;
        }

        var gameplayMap = inputActions.FindActionMap("Gameplay");
        if (gameplayMap == null)
        {
            CreateFallbackInputActions();
            return;
        }

        moveAction = gameplayMap.FindAction("Move");
        jumpAction = gameplayMap.FindAction("Jump");
        sprintAction = gameplayMap.FindAction("Sprint");

        if (moveAction == null || jumpAction == null || sprintAction == null)
        {
            CreateFallbackInputActions();
            return;
        }

        jumpAction.performed += OnJumpPerformed;
        gameplayMap.Enable();
    }

    void CreateFallbackInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");

        sprintAction = new InputAction("Sprint", InputActionType.Button);
        sprintAction.AddBinding("<Keyboard>/leftShift");

        moveAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();

        jumpAction.performed += OnJumpPerformed;
    }

    void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (isGrounded && canJump)
        {
            Jump();
        }
    }

    void Update()
    {
        if (!isGameActive) return;

        GetInput();
        gameTime += Time.deltaTime;
        UpdateTimerText();
        CheckGrounded();

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }

        // Аварийный сброс если улетел слишком высоко
        if (transform.position.y < -10f || transform.position.y > 50f)
        {
            transform.position = new Vector3(0, 2f, 0);
            rb.linearVelocity = Vector3.zero;
        }
    }

    void GetInput()
    {
        if (moveAction != null) moveInput = moveAction.ReadValue<Vector2>();
        if (sprintAction != null) sprintPressed = sprintAction.ReadValue<float>() > 0.1f;
    }

    void FixedUpdate()
    {
        if (!isGameActive) return;

        MovePlayer();
        LimitVelocity(); // ВАЖНО: ограничиваем скорость каждый кадр
    }

    void MovePlayer()
    {
        float currentSpeed = sprintPressed ? speed * sprintMultiplier : speed;

        Vector3 movement = new Vector3(moveInput.x, 0.0f, moveInput.y);

        if (Camera.main != null)
        {
            movement = Camera.main.transform.TransformDirection(movement);
        }
        movement.y = 0;

        if (movement.magnitude > 0.1f)
        {
            // Используем VelocityChange для более точного контроля
            rb.AddForce(movement.normalized * currentSpeed, ForceMode.VelocityChange);
        }

        // Добавляем дополнительное сопротивление когда не двигаемся
        if (movement.magnitude < 0.1f && isGrounded)
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(-horizontalVelocity * 5f, ForceMode.Acceleration);
        }
    }

    void LimitVelocity()
    {
        // Ограничиваем горизонтальную скорость
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude > maxVelocity)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxVelocity;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }

        // Ограничиваем вертикальную скорость (особенно при падении)
        if (Mathf.Abs(rb.linearVelocity.y) > maxVelocity * 1.5f)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -maxVelocity * 1.5f, maxVelocity * 2f), rb.linearVelocity.z);
        }
    }

    void Jump()
    {
        // Сбрасываем вертикальную скорость перед прыжком
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        PlaySound(jumpSound);
        canJump = false;
    }

    void CheckGrounded()
    {
        bool wasGrounded = isGrounded;

        RaycastHit hit;
        isGrounded = Physics.Raycast(groundCheckPoint.position, Vector3.down, out hit,
                                   groundCheckDistance, groundLayer);

        Debug.DrawRay(groundCheckPoint.position, Vector3.down * groundCheckDistance,
                     isGrounded ? Color.green : Color.red);

        if (!wasGrounded && isGrounded)
        {
            canJump = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            CollectCoin(other.gameObject);
        }
        else if (other.CompareTag("DeathZone"))
        {
            GameOver();
        }
    }

    void CollectCoin(GameObject coin)
    {
        coin.SetActive(false);
        score++;
        PlaySound(coinSound);
        UpdateScoreText();

        if (score >= totalCoins) WinGame();
    }

    void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = $"Монеты: {score}/{totalCoins}";
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60);
            int seconds = Mathf.FloorToInt(gameTime % 60);
            timerText.text = $"Время: {minutes:00}:{seconds:00}";
        }
    }

    void WinGame()
    {
        isGameActive = false;
        if (winPanel != null) winPanel.SetActive(true);
    }

    void GameOver()
    {
        isGameActive = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        if (inputActions != null) inputActions.FindActionMap("Gameplay")?.Enable();
    }

    void OnDisable()
    {
        if (inputActions != null) inputActions.FindActionMap("Gameplay")?.Disable();
    }

    void OnDestroy()
    {
        if (jumpAction != null) jumpAction.performed -= OnJumpPerformed;
    }
}