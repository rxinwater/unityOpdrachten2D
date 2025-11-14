using UnityEngine;
using UnityEngine.InputSystem;

public class Movement2D : MonoBehaviour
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
        if (Input.GetKey(KeyCode.A)) movement.x -= 1; Debug.Log("movement left");
        if (Input.GetKey(KeyCode.D)) movement.x += 1; Debug.Log("movement right");

        transform.position += movement * movementSpeed * Time.deltaTime;
        

    }
}
