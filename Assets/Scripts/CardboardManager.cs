using UnityEngine;
using Google.XR.Cardboard;
using UnityEngine.XR.Management;
using System.Collections;

public class CardboardManager : MonoBehaviour
{
    private bool cardboardReady = false;

    IEnumerator Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // Desktop testing: Skip Cardboard initialization
        #if UNITY_EDITOR

        Debug.Log("Running in Unity Editor. Skipping Cardboard initialization.");
        yield break;

        #else

        Debug.Log("Starting Cardboard initialization...");

        XRGeneralSettings xrSettings = XRGeneralSettings.Instance;

        if (xrSettings == null)
        {
            Debug.LogError("XRGeneralSettings.Instance is NULL!");
            yield break;
        }

        XRManagerSettings xrManager = xrSettings.Manager;

        if (xrManager == null)
        {
            Debug.LogError("XR Manager is NULL!");
            yield break;
        }

        // Wait for XR initialization
        while (!xrManager.isInitializationComplete)
        {
            yield return null;
        }

        if (xrManager.activeLoader == null)
        {
            Debug.LogError("Cardboard XR Loader failed to initialize!");
            yield break;
        }

        Debug.Log("Cardboard XR initialized successfully!");

        cardboardReady = true;

        // Check for saved device parameters
        if (!Api.HasDeviceParams())
        {
            Debug.Log("Scanning for Cardboard device parameters...");
            Api.ScanDeviceParams();
        }
        else
        {
            Debug.Log("Existing Cardboard device parameters found.");
        }

        #endif
    }

    void Update()
    {
        // Cardboard functionality is unnecessary in the Unity Editor
        #if UNITY_EDITOR
        return;
        #else

        if (!cardboardReady)
            return;

        if (Api.IsGearButtonPressed)
        {
            Api.ScanDeviceParams();
        }

        if (Api.IsCloseButtonPressed)
        {
            Application.Quit();
        }

        if (Api.IsTriggerHeldPressed)
        {
            Api.Recenter();
        }

        if (Api.HasNewDeviceParams())
        {
            Api.ReloadDeviceParams();
        }

        Api.UpdateScreenParams();

        #endif
    }
}