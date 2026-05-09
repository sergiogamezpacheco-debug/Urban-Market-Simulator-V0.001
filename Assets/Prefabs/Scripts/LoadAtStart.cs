using UnityEngine;

public class LoadAtStart : MonoBehaviour
{
    void Start()
    {
        GetComponent<CharacterSaveLoad>().LoadCharacter();
    }
}
