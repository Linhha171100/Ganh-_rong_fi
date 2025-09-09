using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class UIManager : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    [Header("Panels")]
    public GameObject panelGanhRong;
    public GameObject panelMission;

    public GameObject panelTableLeft;

    public GameObject panelQuick;

    [Header("Buttons")]
    public Button btnGanhRong;
    public Button btnMission;

    public Button btnShowBar;

    public Button btnHidenBar;

    public Button BtnPanelQuick;

    void Start()
    {
        // Gán sự kiện click
        btnGanhRong.onClick.AddListener(ShowGanhRong);
        btnMission.onClick.AddListener(ShowMission);

        btnShowBar.onClick.AddListener(ShowBar);
        btnHidenBar.onClick.AddListener(HidenBar);

        BtnPanelQuick.onClick.AddListener(ShowPanelQuick);

        // Mặc định hiển thị Panel GanhRong
        ShowBar();
        ShowGanhRong();
        HidePanelQuick();

    }

    void ShowGanhRong()
    {
        panelGanhRong.SetActive(true);
        panelMission.SetActive(false);
    }

    void ShowMission()
    {
        panelGanhRong.SetActive(false);
        panelMission.SetActive(true);
    }

    void ShowBar()
    {
        panelTableLeft.SetActive(true);
        btnHidenBar.gameObject.SetActive(true);
        btnShowBar.gameObject.SetActive(false);
    }

    void HidenBar()
    {
        panelTableLeft.SetActive(false);
        btnShowBar.gameObject.SetActive(true);
        btnHidenBar.gameObject.SetActive(false);
    }

    public void ShowPanelQuick()
    {
        panelQuick.SetActive(true);
    }
    
    public void HidePanelQuick()
    {
        panelQuick.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowPanelQuick();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HidePanelQuick();
    }
}
