using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public GameObject doorObject;

    private bool doorOpened = false;
    private bool isPlayerNear = false;

    private float doorRotationSpeed = 2f;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public ChecklistManagement checklistManager;

    // Start is called before the first frame update
    void Start()
    {
        closedRotation = doorObject.transform.rotation;
        openRotation = Quaternion.Euler(0, -90, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(!doorOpened && isPlayerNear && Input.GetKeyDown(KeyCode.E)) {
            doorOpened = true;
            Destroy(doorObject);

            if (checklistManager != null)
            {
                if (gameObject.CompareTag("Objective1")){
                    Debug.Log("First door open!");
                    checklistManager.CheckObjective(0); // Complete the first objective - "Spot the fire"
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!doorOpened && other.CompareTag("Player"))
        {
            Debug.Log("Player is near the door!");
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!doorOpened && other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}
