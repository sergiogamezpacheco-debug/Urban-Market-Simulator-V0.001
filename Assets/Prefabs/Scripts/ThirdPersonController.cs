using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public float walkSpeed = 0.8f;
    public float runSpeed = 2.4f;
    public float rotationSpeed = 5f;
    public float gravity = -9.81f;
    public Transform cameraTransform; // Cámara de tercera persona

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A/D
        float v = Input.GetAxisRaw("Vertical");   // W/S
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        Transform referenceCamera = Camera.main.transform;

        // Dirección de movimiento
        Vector3 inputDir;

        if (CameraSwitcher.isFirstPerson)
        {
            // En primera persona: seguir la orientación del personaje (que rota con el ratón)
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = transform.right;
            right.y = 0f;
            right.Normalize();

            inputDir = forward * v + right * h;
        }
        else
        {
            // En tercera persona: seguir la cámara
            Vector3 camForward = referenceCamera.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = referenceCamera.right;
            camRight.y = 0f;
            camRight.Normalize();

            inputDir = camForward * v + camRight * h;
        }

        inputDir.Normalize();

        float speed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = inputDir * speed;

        // Gravedad
        if (controller.isGrounded)
            verticalVelocity = -2f * Time.deltaTime;
        else
            verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Rotación SOLO en tercera persona (en primera rota con el ratón)
        if (!CameraSwitcher.isFirstPerson)
        {
            if (inputDir.magnitude >= 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(inputDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        // Animaciones
        float animSpeed = 0f;
        if (inputDir.magnitude > 0.1f)
            animSpeed = isRunning ? 1f : 0.5f;

        animator.SetFloat("Speed", animSpeed, 0.1f, Time.deltaTime);
    }
}
