using UnityEngine;

public class ArchitypeLogger : MonoBehaviour
{
    void Start()
    {
        foreach (GameObject obj in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            PrintHierarchy(obj, 0);
        }
    }

    void PrintHierarchy(GameObject obj, int indent)
    {
        string space = new string('-', indent);
        Debug.Log($"{space} {obj.name} (Components: {string.Join(", ", obj.GetComponents<Component>())})");
        foreach (Transform child in obj.transform) PrintHierarchy(child.gameObject, indent + 2);
    }
}