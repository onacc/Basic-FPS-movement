using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public float sensX = 150f;
    public float sensY = 150f;
    public float sensitivityMultiplier = 1f;

    [Header("Wallrun Tilt")]
    public float tiltAngle = 15f;
    public float tiltSpeed = 6f;

    public Transform orientation;

    float xRotation;
    float yRotation;
    float currentTilt;
    float targetTilt;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX * sensitivityMultiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY * sensitivityMultiplier;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotat cam and orientatio
        transform.rotation = Quaternion.Euler(xRotation, yRotation, currentTilt);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        // Smoothly interpolate camera tilt
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, Time.deltaTime * tiltSpeed);
    }

    // Called by PlayerMovement when wallrunning starts
    public void StartWallRunTilt(int direction)
    {
        targetTilt = tiltAngle * direction;
    }

    // Called by PlayerMovement when wallrunning stops
    public void StopWallRunTilt()
    {
        targetTilt = 0f;
    }

    // change sens
    public void SetSensitivity(float newSens)
    {
        sensitivityMultiplier = newSens;
    }
}



