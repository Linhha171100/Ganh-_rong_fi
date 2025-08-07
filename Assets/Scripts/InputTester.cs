using UnityEngine;

public class InputTester : MonoBehaviour
{
    void Update()
    {
        // Test input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool jump = Input.GetButton("Jump");
        
        if (h != 0 || v != 0 || jump)
        {
            Debug.Log($"Input detected - H: {h}, V: {v}, Jump: {jump}");
        }
        
        // Test key presses
        if (Input.GetKey(KeyCode.W)) Debug.Log("W pressed");
        if (Input.GetKey(KeyCode.A)) Debug.Log("A pressed");
        if (Input.GetKey(KeyCode.S)) Debug.Log("S pressed");
        if (Input.GetKey(KeyCode.D)) Debug.Log("D pressed");
        if (Input.GetKey(KeyCode.Space)) Debug.Log("Space pressed");
    }
} 