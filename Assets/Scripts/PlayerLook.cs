using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] float mouseSensitivity;
    [SerializeField] float bottomAngle;
    [SerializeField] float topAngle;
    [SerializeField] float xRotationSpeed;
    [SerializeField] float yRotationSpeed;


    float desiredYRotation;
    float desiredXRotation;
    float currentXRotation;
    float currentYRotation;
    float rotationXVelocity;
    float rotationYVelocity;

    Camera camera;
    float mouseY;
    float mouseX;

    // Start is called before the first frame update
    void Start()
    {
        camera = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        MouseInputMovement();

    }
    private void FixedUpdate()
    {
        Rotate();
    }
    private void MouseInputMovement() {
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");

        desiredXRotation=desiredXRotation-(mouseY * mouseSensitivity);
        desiredYRotation=desiredYRotation+(mouseX * mouseSensitivity);

        desiredXRotation = Mathf.Clamp(desiredXRotation, topAngle, bottomAngle);

    }

    private void Rotate()
    {
        currentYRotation = Mathf.SmoothDamp(currentYRotation, desiredYRotation, ref rotationYVelocity, yRotationSpeed);
        currentXRotation = Mathf.SmoothDamp(currentXRotation, desiredXRotation, ref rotationXVelocity, xRotationSpeed);
        transform.rotation = Quaternion.Euler(0, currentYRotation, 0);
        camera.transform.localRotation=Quaternion.Euler(currentXRotation,0,0);
    }
}
