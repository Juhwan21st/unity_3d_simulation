using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireSceneInteraction : MonoBehaviour
{

    public ChecklistManagement checklistManager;
    public FireExtinguisherInteraction fireExtinguisherInteraction;
    public GameObject endGamePrompt;
    private AudioSource fireAudioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        fireAudioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (endGamePrompt.activeInHierarchy)
        {
            StopFireSound();
        }
    }

    private void StopFireSound()
    {
        if (fireAudioSource.isPlaying)
        {
            fireAudioSource.Stop();
            Debug.Log("Fire sound stopped as EndGamePrompt is activated.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(checklistManager != null)
        {
            if (other.CompareTag("Player"))
            {
                if (!checklistManager.fireSpotted)
                {
                    checklistManager.fireSpotted = true;

                    Debug.Log("Spotted the fire");
                    checklistManager.CheckObjective(0); // Complete the first objective - "Spot the fire"
                }
                if(checklistManager.fireSpotted && fireExtinguisherInteraction.isExtinguisherPickedup)
                {
                    checklistManager.backToFireScene = true;

                    Debug.Log("Came back to the fire scene");
                    checklistManager.CheckObjective(2); // Complete the first objective - "Go back to the fire scene"
                }
            }
        }

    }
}
