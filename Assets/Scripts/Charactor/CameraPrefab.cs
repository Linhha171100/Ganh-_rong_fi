using UnityEngine;

public class CameraPrefab : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera cam;
    [SerializeField] private AudioListener audioListener;
    
    void Awake()
    {
        // Get or add Camera component
        if (cam == null)
        {
            cam = GetComponent<Camera>();
            if (cam == null)
            {
                cam = gameObject.AddComponent<Camera>();
            }
        }
        
        // Get or add AudioListener component
        if (audioListener == null)
        {
            audioListener = GetComponent<AudioListener>();
            if (audioListener == null)
            {
                audioListener = gameObject.AddComponent<AudioListener>();
            }
        }
        
        // Setup camera settings
        SetupCamera();
        
        // Add SimpleCameraController if not present
        if (GetComponent<SimpleCameraController>() == null)
        {
            gameObject.AddComponent<SimpleCameraController>();
        }
    }
    
    void SetupCamera()
    {
        // Basic camera settings
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.backgroundColor = Color.black;
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 1000f;
        
        // Camera position and rotation
        transform.position = new Vector3(0, 5, -8);
        transform.rotation = Quaternion.Euler(15, 0, 0);
        
        Debug.Log("Camera prefab setup complete");
    }
    
    // Public method to get camera component
    public Camera GetCamera()
    {
        return cam;
    }
    
    // Public method to get audio listener
    public AudioListener GetAudioListener()
    {
        return audioListener;
    }
}



