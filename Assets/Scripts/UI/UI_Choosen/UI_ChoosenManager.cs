using UnityEngine;

public class UI_ChoosenManager : MonoBehaviour
{
    public static UI_ChoosenManager Instance;

    public enum PlayerType { None, Boy, Girl }
    public PlayerType SelectedPlayer = PlayerType.None;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
}
