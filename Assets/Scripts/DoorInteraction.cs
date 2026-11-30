using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] Transform door;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float openDuration = 1.5f;

    [Header("Scene Settings")]
    [SerializeField] string gameSceneName = "GameScene";

    bool isOpen;
    bool isOpening;

    public void Interact()
    {
        if (isOpen || isOpening)
            return;

        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        isOpening = true;

        Quaternion startRotation = door.localRotation;
        Quaternion targetRotation = startRotation *
            Quaternion.Euler(0f, openAngle, 0f);

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;

            door.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                elapsed / openDuration
            );

            yield return null;
        }

        door.localRotation = targetRotation;

        isOpen = true;
        isOpening = false;

        // load the game scene
        SceneManager.LoadScene(gameSceneName);
    }
}