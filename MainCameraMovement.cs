using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCameraMovement : MonoBehaviour
{
    public Transform target; // Corrected from 'transform' to 'Transform'
    public float distance = 6.0f; // Corrected '6.of' to '6.0f'
    public float height = 3.0f; // Corrected '3.of' to '3.0f'

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        // Calculate the new position of the camera
        Vector3 newPosition = target.position;
        newPosition -= target.rotation * Vector3.forward * distance; // Move the camera backwards from the target
        newPosition.y += height; // Adjust the camera height

        transform.position = newPosition; // Set the camera's position

        // Make the camera look at the target
        transform.LookAt(target);
    }
}
