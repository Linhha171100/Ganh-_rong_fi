using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectCharactor : MonoBehaviour
{
    
    public void SelectBoy()
    {
        UI_ChoosenManager.Instance.SelectedPlayer = UI_ChoosenManager.PlayerType.Boy;
        SceneManager.LoadScene("Scene_main");
    }

    public void SelectGirl()
    {
        UI_ChoosenManager.Instance.SelectedPlayer = UI_ChoosenManager.PlayerType.Girl;
        SceneManager.LoadScene("Scene_main");
    }
}
