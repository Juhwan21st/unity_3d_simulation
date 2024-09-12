using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireSceneInteraction : MonoBehaviour
{

    public ChecklistManagement checklistManager;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(checklistManager != null)
        {
            if (other.CompareTag("Player"))
            {
                if (!ChecklistManagement.fireSpotted)
                {
                    ChecklistManagement.fireSpotted = true;

                    Debug.Log("Spotted the fire");
                    checklistManager.CheckObjective(0); // Complete the first objective - "Spot the fire"
                }
                else
                {
                    ChecklistManagement.backToFireScene = true;

                    Debug.Log("Came back to the fire scene");
                    checklistManager.CheckObjective(2); // Complete the first objective - "Go back to the fire scene"
                }
            }
        }

    }
}
