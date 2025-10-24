using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UseCart : MonoBehaviour
{
    [Header("Database cart")]
    public DBCart cartDB;

    public UserInventoryDatabase userInventoryDatabase;

    [Header("UI Cart")]

    public RectTransform CartPanel;

    public RectTransform CartGrid;

    public GameObject SlotCartPrefab;


    public Button CartButton;

    public int cartSlots = 1;

    public static UseCart Instance;

    private List<InventoryItemAccess> CartSlotsList = new List<InventoryItemAccess>();

    
}
