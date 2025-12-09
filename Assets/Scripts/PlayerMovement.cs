using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    #region editor_variables
    [Header("Movement")]
    [SerializeField] float accelerationSpeed;
    [SerializeField] float deaccelerationSpeed;
    [SerializeField] float maxSpeed;
    [Header("Jump")]
    [SerializeField] float jumpForce;
    [Header("Raycast-Ground")]
    [SerializeField] LayerMask groundMask;
    [SerializeField] float rayLength;
    #endregion

    Vector2 horizontalMovement;

    bool isGrounded;
    bool jumpPressed;
    Ray ray;
    Rigidbody rb;
    float horizontal;
    float vertical;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
        Movement();
    }

    // Update is called once per frame
    void Update()
    {
        InputPlayer();
    }

    private void InputPlayer()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
    }

    private void Movement() { 
    rb.AddRelativeForce(horizontal*accelerationSpeed*Time.deltaTime,0,vertical*accelerationSpeed*Time.deltaTime);

        horizontalMovement = new Vector2(rb.velocity.x,rb.velocity.z);

        if (horizontalMovement.magnitude > maxSpeed) {
            horizontalMovement = horizontalMovement.normalized * maxSpeed;
            rb.velocity = new Vector3 (horizontalMovement.x,rb.velocity.y,horizontalMovement.y);
        }
    }
}
