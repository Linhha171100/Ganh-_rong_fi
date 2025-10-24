using UnityEngine;
using UnityEngine.UI;

public class UI_Scene_choosen_view : MonoBehaviour
{
    [Header("Panel Girl")]

    public GameObject panelStartGameGirl;

    public GameObject panelOtherFunctionGirl;
    public GameObject panelOtherFunctionGirl_1;

    public Button Btn_StartGameGirl;

    public Button Btn_OtherFunctionGirl;

    public Button Btn_OtherFunctionGirl_1;

    [Header("Panel Boy")]
    public GameObject panelStartGameBoy;

    public GameObject panelOtherFunctionBoy;

    public GameObject panelOtherFunctionBoy_1;

    public Button Btn_StartGameBoy;

    public Button Btn_OtherFunctionBoy;

    public Button Btn_OtherFunctionBoy_1;

    private void Start()
    {
        // Gán sự kiện cho các nút
        Btn_StartGameGirl.onClick.AddListener(ShowGirlPanel);
        Btn_OtherFunctionGirl.onClick.AddListener(ShowOtherFunctionGirl);
        Btn_OtherFunctionGirl_1.onClick.AddListener(ShowOtherFunctionGirl_1);

        Btn_StartGameBoy.onClick.AddListener(showBoyPanelStartGame);
        Btn_OtherFunctionBoy.onClick.AddListener(ShowOtherFunctionBoy);
        Btn_OtherFunctionBoy_1.onClick.AddListener(ShowOtherFunctionBoy_1);

        ShowGirlPanel();

        showBoyPanelStartGame();
    }

    public void ShowGirlPanel()
    {
        panelStartGameGirl.SetActive(true);
        panelOtherFunctionGirl.SetActive(false);
        panelOtherFunctionGirl_1.SetActive(false);
    }

    public void ShowOtherFunctionGirl()
    {
        panelStartGameGirl.SetActive(false);
        panelOtherFunctionGirl.SetActive(true);
        panelOtherFunctionGirl_1.SetActive(false);
    }

    public void ShowOtherFunctionGirl_1()
    {
        panelStartGameGirl.SetActive(false);
        panelOtherFunctionGirl.SetActive(false);
        panelOtherFunctionGirl_1.SetActive(true);
    }

    public void showBoyPanelStartGame()
    {
        panelStartGameBoy.SetActive(true);
        panelOtherFunctionBoy.SetActive(false);
        panelOtherFunctionBoy_1.SetActive(false);
    }

    public void ShowOtherFunctionBoy()
    {
        panelStartGameBoy.SetActive(false);
        panelOtherFunctionBoy.SetActive(true);
        panelOtherFunctionBoy_1.SetActive(false);
    }

    public void ShowOtherFunctionBoy_1()
    {
        panelStartGameBoy.SetActive(false);
        panelOtherFunctionBoy.SetActive(false);
        panelOtherFunctionBoy_1.SetActive(true);
    }
}
