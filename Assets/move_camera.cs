using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move_camera : MonoBehaviour
{
    public Transform target;              // Nhân vật
    public Vector3 offset = new Vector3(0, 2, -5);
    public float rotationSpeed = 5f;
    public float zoomSpeed = 2f;
    public float minZoom = 2f;
    public float maxZoom = 10f;

    private float currentZoom = 5f;
    private float currentRotationX = 0f;
    private float currentRotationY = 0f;

    void Start()
    {
        currentZoom = offset.magnitude;
        Vector3 angles = transform.eulerAngles;
        currentRotationX = angles.x;
        currentRotationY = angles.y;
    }

    void LateUpdate()
    {
        // Xoay camera theo chuột
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = -Input.GetAxis("Mouse Y") * rotationSpeed;
        currentRotationY += mouseX;
        currentRotationX += mouseY;
        currentRotationX = Mathf.Clamp(currentRotationX, -40f, 80f); // Giới hạn nhìn lên/xuống

        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);

        // Zoom camera bằng con lăn
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentZoom -= scroll * zoomSpeed;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

        // Tính vị trí camera
        Vector3 newOffset = rotation * new Vector3(0, 0, -currentZoom);
        transform.position = target.position + newOffset + Vector3.up * offset.y;
        transform.LookAt(target.position + Vector3.up * offset.y);
    }
}
