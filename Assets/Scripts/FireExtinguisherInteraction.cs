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
    public GameObject endGamePrompt;

    public bool isExtinguisherPickedup = false; // Indicates if the fire extinguisher has been picked up
    private bool hasPinRemoved = false;   // Indicates if the pin has been removed
    private bool isHoseAimed = false;     // Indicates if the hose has been aimed
    private bool isPlayerNear = false;    // Tracks if the player is near the extinguisher

    // Reference to the player's camera
    private Transform playerCamera;

    public ParticleSystem foamSpray; // Reference to the particle system for the foam spray

     public AudioClip foamSound;      
     private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        // Find the player's camera by tag
        playerCamera = Camera.main.transform;
        foamSpray.Stop(); // Stops the foam spray effect at the start

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Checklistmanager must be assigned
        if (checklistManager != null)
        {
            // Player can pick up the extinguisher if near and has not yet picked up
            if (isPlayerNear)
            {
                if (Input.GetKeyDown(KeyCode.Z) && !isExtinguisherPickedup)
                {
                    PickUpExtinguisher(); // Call function to pick up the extinguisher
                    checklistManager.CheckObjective(1); // Complete the first objective - "Find fire extinguisher"
                }
            }

            if (checklistManager.backToFireScene)
            {
                // Player removes the pin with the X key
                if (Input.GetKeyDown(KeyCode.X) && isExtinguisherPickedup && !hasPinRemoved)
                {
                    RemovePin();
                    checklistManager.CheckObjective(3); // Complete the first objective - "Pull off pin"
                }
            }

            // Player aims the hose with the C key (you can keep this as a one-time action)
            if (Input.GetKeyDown(KeyCode.C) && hasPinRemoved && !isHoseAimed)
            {
                AimHose();
                checklistManager.CheckObjective(4); // Complete the first objective - "Aim the nozzle"
            }

            // Player holds the left mouse button to spray foam and releases to stop
            if (isHoseAimed)
            {
                // When the player holds down the left mouse button, start the foam spray
                if (Input.GetMouseButton(0))
                {
                    if (!foamSpray.isPlaying) // Only play if it's not already spraying
                    {
                        SqueezeHandle(); // Squeeze the handle when the spray starts
                        checklistManager.CheckObjective(5); // Complete the first objective - "Squeeze the handle"

                        StartCoroutine(WaitAndSweep());

                        // Play the foam sound
                        audioSource.clip = foamSound;
                        audioSource.Play();
                    }
                }

                // When the player releases the left mouse button, stop the foam spray
                if (Input.GetMouseButtonUp(0))
                {
                    if (foamSpray.isPlaying) // Only stop if it's currently playing
                    {
                        ReleaseHandle(); // Stop the spray

                        // Stop the foam sound
                        audioSource.Stop();
                    }
                }

                if (Extinguish.allFireExtinguished)
                {
                    checklistManager.CheckObjective(7); // Complete the first objective - "Fully extinguish the fire"
                    endGamePrompt.SetActive(true);
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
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
        // Squeeze the handle and start the spray
        Debug.Log("Squeezed the handle.");

        // Rotate the Lower Handle by -86 degrees along the local X axis
        ExtinguisherLowerHandle.transform.localRotation = Quaternion.Euler(-86, 0, 0);  // Rotates around X-axis by -86 degrees

        // Play the particle system for the foam spray
        foamSpray.Play();
    }

    void ReleaseHandle()
    {
        // Stop the foam spray
        Debug.Log("Released the handle.");

        // Stop the particle system for the foam spray
        foamSpray.Stop();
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

    IEnumerator WaitAndSweep()
    {
        yield return new WaitForSeconds(2f);
        checklistManager.CheckObjective(6); // Complete the first objective - "Sweep the nozzle"
    }
}