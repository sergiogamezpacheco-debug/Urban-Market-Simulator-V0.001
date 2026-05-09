using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject thirdPersonCamera;
    public GameObject firstPersonCamera;
    public static bool isFirstPerson = false;

    void Start()
    {
        thirdPersonCamera.SetActive(true);
        firstPersonCamera.SetActive(false);
        isFirstPerson = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            isFirstPerson = !isFirstPerson;

            thirdPersonCamera.SetActive(!isFirstPerson);
            firstPersonCamera.SetActive(isFirstPerson);
        }
    }
}
