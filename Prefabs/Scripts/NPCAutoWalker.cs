using UnityEngine;

public class NPCAutoWalker : MonoBehaviour
{
    public float moveSpeed = 1.5f;

    void Update()
    {
        // Avanza constantemente en su dirección Z local
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }
}
