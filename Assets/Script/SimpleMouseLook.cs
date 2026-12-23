using UnityEngine;

public class SimpleMouseLook : MonoBehaviour
{
    public float sensitivity = 3f;
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // Start from the camera's current angle
        Vector3 rot = transform.localRotation.eulerAngles;
        rotationY = rot.y;
        rotationX = rot.x;
    }

    void Update()
    {
        // Hold Right Mouse Button to look around in Game Mode
        if (Input.GetMouseButton(1))
        {
            rotationY += Input.GetAxis("Mouse X") * sensitivity;
            rotationX -= Input.GetAxis("Mouse Y") * sensitivity;

            // Prevent flipping upside down
            rotationX = Mathf.Clamp(rotationX, -85f, 85f);

            transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
    }
}