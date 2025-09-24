using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Configuración de movimiento
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float slideSpeed = 12f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    public float mouseSensitivity = 100f; // Sensibilidad del ratón
    public float slideDuration = 0.5f; // Duración del deslizamiento

    // Referencias
    private CharacterController controller;
    private Transform playerCamera;
    private Vector3 velocity; // Para la gravedad
    private bool isGrounded; // Detectar si está en el suelo
    private bool isSliding = false; // Detectar si está deslizándose

    private float xRotation = 0f; // Rotación acumulativa del eje X
    private float slideTimer = 0f;
    private float currentSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>().transform;

        // Bloquear el cursor
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        ApplyGravity();
    }

    private void HandleMouseLook()
    {
        // Entrada del ratón
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotar la cámara verticalmente (eje X)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Limitar la rotación para evitar giros completos

        // Aplicar la rotación a la cámara
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotar el cuerpo del jugador (eje Y)
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        // Verificar si está en el suelo
        isGrounded = controller.isGrounded;

        // Resetear deslizamiento si ya terminó
        if (isSliding && slideTimer <= 0)
        {
            isSliding = false;
        }

        if (isSliding)
        {
            Vector3 slideDirection = transform.forward;
            controller.Move(slideDirection * slideSpeed * Time.deltaTime);
            slideTimer -= Time.deltaTime;
            return;
        }

        // Movimiento básico
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Sprint (Shift)
        currentSpeed = walkSpeed;
        if (Input.GetKey(KeyCode.LeftShift) && move != Vector3.zero)
        {
            currentSpeed = sprintSpeed;
        }

        // Deslizamiento (Control)
        if (Input.GetKeyDown(KeyCode.LeftControl) && move != Vector3.zero && isGrounded && !isSliding)
        {
            isSliding = true;
            slideTimer = slideDuration;
            return;
        }

        // Aplicar movimiento
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Salto
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void ApplyGravity()
    {
        // Aplicar gravedad
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}