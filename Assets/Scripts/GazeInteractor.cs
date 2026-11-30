
using UnityEngine;
using UnityEngine.InputSystem;

public class GazeInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;
    [SerializeField] private BlockSpawner spawner;
    [SerializeField] private GameManager game;

    [Header("Gaze Settings")]
    [SerializeField] private float maxDistance = 15f;

    [Header("Held Block Settings")]
    [SerializeField] private float holdDistance = 1.2f;
    [SerializeField] private float holdHeight = -0.35f;
    [SerializeField] private float holdSpeed = 12f;

    private Block held;

    // Detect Google Cardboard trigger input.
    static bool Tapped()
    {
    #if UNITY_EDITOR

        return Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

    #else

        return Google.XR.Cardboard.Api.IsTriggerPressed;

    #endif
    }

    private void Update()
    {
        if (head == null || spawner == null || game == null)
            return;

        // Create a ray originating from the center of the Main Camera.
        Ray ray = new Ray(head.position, head.forward);

        // Detect the object directly in front of the camera.
        bool hasHit = Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxDistance
        );

        // Read Cardboard trigger input.
        bool tap = Tapped();

        if (tap && hit.collider != null){
            DoorInteraction door = hit.collider.GetComponentInParent<DoorInteraction>();

            if (door != null)
            {
                door.Interact();
            }
        }

        // Handle block selection or placement.
        if (held == null)
        {
            SelectBlock(hasHit, hit, tap);
        }
        else
        {
            MoveHeldBlock();
            PlaceBlock(hasHit, hit, tap);
        }
    }

    private void SelectBlock(
        bool hasHit,
        RaycastHit hit,
        bool tap)
    {
        if (!hasHit || !tap)
            return;

        Block block = hit.collider.GetComponentInParent<Block>();

        if (block == null)
            return;

        // Only allow selection of the front block.
        if (block != spawner.Front)
            return;

        held = spawner.TakeFront();

        if (held == null)
            return;

        held.SetPhysical(false);
        held.SetHighlight(true);
    }

    private void MoveHeldBlock()
    {
        Vector3 hoverPosition =
            head.position +
            head.forward * holdDistance +
            head.up * holdHeight;

        held.transform.position = Vector3.Lerp(
            held.transform.position,
            hoverPosition,
            holdSpeed * Time.deltaTime
        );
    }

    private void PlaceBlock(
        bool hasHit,
        RaycastHit hit,
        bool tap)
    {
        if (!hasHit || !tap)
            return;

        CacheSlot slot = hit.collider.GetComponentInParent<CacheSlot>();

        if (slot == null)
            return;

        // Try to place the block in the selected cache slot.
        if (game.TryPlace(held, slot))
        {
            held.SetHighlight(false);
            held = null;
        }
    }
}