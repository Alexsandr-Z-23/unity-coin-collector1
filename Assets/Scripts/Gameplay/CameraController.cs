using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("=== FOLLOW SETTINGS ===")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 2, -5);
    public float followSpeed = 5f;
    public float rotationSpeed = 2f;

    [Header("=== MOUSE LOOK ===")]
    public bool enableMouseLook = true;
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 60f;

    [Header("=== COLLISION DETECTION ===")]
    public LayerMask collisionLayer = 1;
    public float collisionOffset = 0.3f;

    private float currentX = 0f;
    private float currentY = 0f;
    private Vector3 actualOffset;

    void Start()
    {
        // Автоматически находим игрока если не назначен
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }

        if (target == null)
        {
            Debug.LogError("CameraController: No target assigned and no Player found in scene!");
            return;
        }

        // Инициализация углов камеры
        Vector3 angles = transform.eulerAngles;
        currentX = angles.y;
        currentY = angles.x;

        actualOffset = offset;

        // Скрываем курсор
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (target == null) return;

        HandleMouseInput();
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleCameraCollision();
        UpdateCameraPosition();
    }

    void HandleMouseInput()
    {
        if (enableMouseLook)
        {
            // Получаем ввод мыши
            currentX += Input.GetAxis("Mouse X") * mouseSensitivity;
            currentY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);
        }
    }

    void HandleCameraCollision()
    {
        Vector3 desiredPosition = target.position + Quaternion.Euler(currentY, currentX, 0) * offset;
        RaycastHit hit;

        if (Physics.Linecast(target.position + Vector3.up * 0.5f, desiredPosition, out hit, collisionLayer))
        {
            actualOffset = hit.point - target.position + hit.normal * collisionOffset;
            actualOffset = Quaternion.Inverse(Quaternion.Euler(currentY, currentX, 0)) * actualOffset;
        }
        else
        {
            actualOffset = offset;
        }
    }

    void UpdateCameraPosition()
    {
        // Расчет позиции камеры
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 targetPosition = target.position + Vector3.up * 1.5f; // Смотрим немного выше игрока
        Vector3 desiredPosition = targetPosition + rotation * actualOffset;

        // Плавное перемещение
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Поворот камеры к игроку
        transform.LookAt(targetPosition);
    }

    // Public методы для внешнего доступа
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void ResetCamera()
    {
        if (target != null)
        {
            currentX = target.eulerAngles.y;
            currentY = 20f;
        }
    }

    public void ToggleMouseLook(bool enable)
    {
        enableMouseLook = enable;
        Cursor.lockState = enable ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enable;
    }
}