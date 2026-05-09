using UnityEngine;
using Character; // Esto sigue siendo útil para llamar a sus funciones

public class CharacterSaveLoad : MonoBehaviour
{
    public MonoBehaviour customizerComponent; // Aquí arrastrarás CharacterCustomizationManager
    private CharacterCustomizationManager customizer;

    void Awake()
    {
        // Convertimos el componente en el tipo correcto
        customizer = customizerComponent as CharacterCustomizationManager;
    }

    public void SaveCharacter()
    {
        if (customizer == null)
        {
            Debug.LogError("No se pudo convertir el componente a CharacterCustomizationManager.");
            return;
        }

        customizer.customization.Save();
        Debug.Log("✅ Personaje guardado en PlayerPrefs");
    }

    public void LoadCharacter()
    {
        if (customizer == null)
        {
            Debug.LogError("No se pudo convertir el componente a CharacterCustomizationManager.");
            return;
        }

        customizer.customization.Load();
        customizer.ApplyCustomization();
        Debug.Log("✅ Personaje cargado desde PlayerPrefs");
    }
}
