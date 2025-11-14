using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    // Called once when the script is loaded
    float movementSpeed = 4f;


    void Start()
    {
        // Setup
    }

    // Called once per frame
    void Update()
    {
        // Movement logic, Draw ish
        Vector3 movement = Vector3.zero;
        if (Input.GetKey(KeyCode.A)) movement.x -= 1; 
        if (Input.GetKey(KeyCode.D)) movement.x += 1; 

        transform.position += movement * movementSpeed * Time.deltaTime;


    }
}
