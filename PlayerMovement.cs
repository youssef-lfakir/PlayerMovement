using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // [SerializeField] keeps the variable private in code, but visible in Unity Inspector
    [SerializeField] private float speed = 8f;

    void Update()
    {
        // GetAxis ensures smooth movement and supports both Keyboard and Controllers
        float horizontalInput = Input.GetAxis("Horizontal");

        // Translate moves the player based on speed and real Time
        transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime);
    }
}
