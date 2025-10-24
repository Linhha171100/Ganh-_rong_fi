using UnityEngine;

public class CartHarvestable : MonoBehaviour
{
    [Header("Input Settings")]
    public KeyCode interactKey = KeyCode.E;
    public float interactRadius = 3f;
    public LayerMask playerLayer = ~0; // optional
    public bool autoFindPlayerByTag = true;
    public string playerTag = "Player";

    [Header("State")]
    public bool isReadyToHarvest;

    private Transform player;
    private CartPlacedContext context;

    void Awake()
    {
        context = GetComponent<CartPlacedContext>();
    }

    void Start()
    {
        if (player == null && autoFindPlayerByTag)
        {
            var go = GameObject.FindGameObjectWithTag(playerTag);
            if (go != null) player = go.transform;
        }
    }

    public void SetReady(bool ready)
    {
        isReadyToHarvest = ready;
    }

    public void SetPlayer(Transform t)
    {
        player = t;
    }

    void Update()
    {
        if (!isReadyToHarvest || player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);
        if (dist <= interactRadius)
        {
            if (Input.GetKeyDown(interactKey))
            {
                Debug.Log("Harvest input received, executing...");
                Harvest();
            }
        }
    }

    public void Harvest()
    {
        // Cộng thưởng vào nhân vật và phát sự kiện nếu cần
        if (context != null && context.cartItem != null)
        {
            float moneyReward = context.cartItem.GetAfterMoneyCart();
            int expReward = context.cartItem.GetAfterEXPCart();

            // Cộng trực tiếp vào CharacterManager (Singleton hiện có trong dự án)
            if (CharacterManager.Instance != null)
            {
                CharacterManager.Instance.Money += moneyReward;
                CharacterManager.Instance.AddExp(expReward);
                // Save character immediately after harvesting
                CharacterManager.Instance.SaveCharacter();
            }
        }

        // Remove placed cart
        if (context != null && context.sourcePoint != null)
        {
            context.sourcePoint.RemoveObject();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}


