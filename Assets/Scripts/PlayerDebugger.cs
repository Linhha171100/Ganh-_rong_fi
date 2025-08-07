using UnityEngine;

public class PlayerDebugger : MonoBehaviour
{
    void Start()
    {
        Debug.Log("PlayerDebugger: Player GameObject found!");
        
        // Kiểm tra các component
        CharacterController cc = GetComponent<CharacterController>();
        Animator anim = GetComponent<Animator>();
        ThirdPersonController controller = GetComponent<ThirdPersonController>();
        
        Debug.Log($"CharacterController: {cc != null}");
        Debug.Log($"Animator: {anim != null}");
        Debug.Log($"ThirdPersonController: {controller != null}");
        
        if (controller == null)
        {
            Debug.LogError("ThirdPersonController script is missing!");
        }
    }
    
    void Update()
    {
        // Kiểm tra input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        if (h != 0 || v != 0)
        {
            Debug.Log($"Input detected: H={h}, V={v}");
        }
    }
} 