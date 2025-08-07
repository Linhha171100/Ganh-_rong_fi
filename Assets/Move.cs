using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed = 5.0f; // Movement speed
    public float rotationSpeed = 720.0f; // Rotation speed

    // Update is called once per frame
    void Update()
    {
        // Get input from keyboard (A/D or Left/Right arrows)
        float moveHorizontal = Input.GetAxis("Horizontal");

        // Calculate movement direction
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, 0.0f);

        // Apply movement to the character
        transform.Translate(movement * speed * Time.deltaTime, Space.World);

        // Rotate the character to face the direction of movement
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
