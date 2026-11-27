
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMobileController : MonoBehaviour
{
    [Header("Velocidades (Estilo 2018)")]
    public float walkSpeed = 5.0f;
    public float runSpeed = 8.5f;
    public float jumpHeight = 1.5f;
    public float gravity = -19.62f;

    [Header("Referências")]
    public Transform cameraHolder;
    public MobileTouchControls touchControls;

    private CharacterController controller;
    private Vector3 velocity;
    private float verticalRotation = 0f;
    private bool isGrounded;

    // Estados do personagem
    public bool isRunning { get; set; }
    public bool isCrouching { get; set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // 1. Rotação da Câmera com o toque na tela
        if (touchControls != null)
        {
            Vector2 look = touchControls.LookDelta;
            transform.Rotate(Vector3.up * look.x);

            verticalRotation -= look.y;
            verticalRotation = Mathf.Clamp(verticalRotation, -35f, 55f);
            if (cameraHolder != null)
            {
                cameraHolder.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
            }
        }

        // 2. Gravidade e Pulo
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void MovePlayer(Vector2 inputDirection)
    {
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = transform.right * inputDirection.x + transform.forward * inputDirection.y;
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}

