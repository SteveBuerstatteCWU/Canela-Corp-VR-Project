using UnityEngine;
using UnityEngine.InputSystem;

public class DesktopLookController : MonoBehaviour
{
    [Header("Mouse Settings")]
    [SerializeField] float sensitivity = 0.15f;
    [SerializeField] float minVerticalAngle = -80f;
    [SerializeField] float maxVerticalAngle = 80f;

    float rotationX;
    float rotationY;

    void Start()
    {
        Vector3 currentRotation = transform.localEulerAngles;

        rotationX = currentRotation.y;
        rotationY = currentRotation.x;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
#if UNITY_EDITOR

        if (Mouse.current == null)
            return;

        // Release cursor with Escape
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Click to recapture cursor
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Read mouse movement
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        rotationX += mouseDelta.x * sensitivity;
        rotationY -= mouseDelta.y * sensitivity;

        rotationY = Mathf.Clamp(
            rotationY,
            minVerticalAngle,
            maxVerticalAngle
        );

        // Rotate camera
        transform.localRotation = Quaternion.Euler(
            rotationY,
            rotationX,
            0f
        );

#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
#endif
    }
}