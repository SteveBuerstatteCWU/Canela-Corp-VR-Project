using UnityEngine;
using UnityEngine.InputSystem;

public class WelcomeDoorInteractor : MonoBehaviour
{
    [SerializeField] Transform head;
    [SerializeField] float maxDistance = 15f;

    void Update()
    {
        // Cast a ray from the player's camera
        Ray ray = new Ray(head.position, head.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            return;

        // Check whether the player clicked or pressed the Cardboard trigger
        bool tap;

#if UNITY_EDITOR
        tap = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        tap = Google.XR.Cardboard.Api.IsTriggerPressed;
#endif

        if (!tap)
            return;

        // Check whether the object being looked at has a DoorInteraction component
        DoorInteraction door = hit.collider.GetComponentInParent<DoorInteraction>();

        if (door != null)
        {
            door.Interact();
        }
    }
}