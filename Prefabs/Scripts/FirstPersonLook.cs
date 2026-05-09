using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public Transform playerBody; // Asigna el cuerpo del jugador (el GameObject que tiene el CharacterController)
    public float mouseSensitivity = 100f;

    private float xRotation = 0f;

    void Start()
    {
        // Bloqueamos el cursor en el centro de la pantalla
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movimiento del ratón
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotación vertical (cámara sola)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f); // Limitar el giro vertical
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotación horizontal (gira el jugador entero)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
