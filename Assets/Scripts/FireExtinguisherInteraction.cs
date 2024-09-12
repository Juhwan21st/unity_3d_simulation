using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireExtinguisherInteraction : MonoBehaviour
{
    public GameObject ExtinguisherHose;
    public GameObject ExtinguisherHose_Aimed;
    public GameObject ExtinguisherPin;
    public GameObject ExtinguisherLowerHandle;
    public ChecklistManagement checklistManager;

    private bool isExtinguisherPickedup = false; // Indicates if the fire extinguisher has been picked up
    private bool hasPinRemoved = false;   // Indicates if the pin has been removed
    private bool isHoseAimed = false;     // Indicates if the hose has been aimed
    private bool isHandleSqueezed = false; // Indicates if the handle has been squeezed
    private bool isPlayerNear = false;    // Tracks if the player is near the extinguisher

    // Reference to the player's camera
    private Transform playerCamera;

    // --- ADDITIONAL CODE FOR THE PARTICLE SYSTEM HERE !!! ---
    /// Reference to the particle system for the foam spray


    // Start is called before the first frame update
    void Start()
    {
        // Find the player's camera by tag
        playerCamera = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        // Checklistmanager must be assigned
        if(checklistManager != null)
        {
            // Player can pick up the extinguisher if near and has not yet picked up
            if (isPlayerNear)
            {
                if (Input.GetKeyDown(KeyCode.Z) && !isExtinguisherPickedup)
                {
                    PickUpExtinguisher(); // Call function to pick up the extinguisher
                    Debug.Log("Find the extingushier!");
                    checklistManager.CheckObjective(1); // Complete the first objective - "Find fire extinguisher"
                }
            }

            if (ChecklistManagement.backToFireScene)
            {
                // Player removes the pin with the X key
                if (Input.GetKeyDown(KeyCode.X) && isExtinguisherPickedup && !hasPinRemoved)
                {
                    RemovePin();
                    Debug.Log("Removed the pin!");
                    checklistManager.CheckObjective(3); // Complete the first objective - "Pull off pin"
                }
            }
            
            // Player aims the hose with the C key
            if (Input.GetKeyDown(KeyCode.C) && hasPinRemoved && !isHoseAimed)
            {
                AimHose();
                Debug.Log("Aimed the nozzle");
                checklistManager.CheckObjective(4); // Complete the first objective - "Aim the nozzle"
            }

            // Player squeezes the handle with the V key, starts the spray effect
            if (Input.GetKeyDown(KeyCode.V) && isHoseAimed && !isHandleSqueezed)
            {
                SqueezeHandle();
                Debug.Log("Squeeze the Handle");
                checklistManager.CheckObjective(5); // Complete the first objective - "Squeeze the handle"
            }
        }
        
    }

    void PickUpExtinguisher()
    {
        Debug.Log("Picked up the extinguisher.");
        isExtinguisherPickedup = true;

        // Parent the fire extinguisher to the player's camera
        this.transform.SetParent(playerCamera);

        // Set the position and rotation to simulate being held in the player's hand (lower right corner)
        this.transform.localPosition = new Vector3(0.35f, -0.3f, 1.4f);  // Adjust values as needed for the correct position
        this.transform.localRotation = Quaternion.Euler(-10, 0, 0);  // Adjust rotation as necessary
    }

    void RemovePin()
    {
        // Deactivates the pin after it's removed
        Debug.Log("Removed the pin.");
        ExtinguisherPin.SetActive(false);
        hasPinRemoved = true;
    }

    void AimHose()
    {
        // Switches between the regular hose and aimed hose models
        Debug.Log("Aimed the hose.");
        ExtinguisherHose.SetActive(false);
        ExtinguisherHose_Aimed.SetActive(true);
        isHoseAimed = true;
    }

    void SqueezeHandle()
    {
        // Disables the handle after squeezing, triggers the foam spray
        Debug.Log("Squeezed the handle.");

        // Rotate the Lower Handle by -86 degrees along the local X axis
        ExtinguisherLowerHandle.transform.localRotation = Quaternion.Euler(-86, 0, 0);  // Rotates around X-axis by -86 degrees

        isHandleSqueezed = true;

        // --- ADDITIONAL LOGIC FOR THE PARTICLE EFFECT HERE !!! ---
    }

    // Detects when the player is near the extinguisher
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player is near");
            isPlayerNear = true;
        }
    }

    // Detects when the player leaves the extinguisher area
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Left");
            isPlayerNear = false;
        }
    }
}
