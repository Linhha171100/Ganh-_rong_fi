using UnityEngine;

public class SaveBootstrapper : MonoBehaviour
{
    public InventoryCartManager cartManager;

    void Start()
    {
        if (cartManager == null) cartManager = FindObjectOfType<InventoryCartManager>();
        if (cartManager != null) cartManager.LoadInventory();
        // Character loaded in CharacterManager.Awake()
    }

    void OnApplicationQuit()
    {
        if (cartManager != null) cartManager.SaveInventory();
        if (CharacterManager.Instance != null) CharacterManager.Instance.SaveCharacter();
    }
}


