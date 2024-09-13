using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Extinguish : MonoBehaviour
{
    [SerializeField]
    public ParticleSystem _fireParticleSystem;
    public static bool allFireExtinguished = false;
    public GameObject endGamePrompt;
    public GameObject checkList;

    private static int allFires;
    private static int extinguished;
    private bool isExtinguished = false;

    void Start()
    {
        // Find all objects with the "Fire" tag to get the total number of fires
        allFires = GameObject.FindGameObjectsWithTag("Fire").Length;
        extinguished = 0;
    }

    private void Update()
    {
        // Check if all fires have been extinguished and trigger the necessary logic
        if ((allFires == extinguished) && !allFireExtinguished)
        {
            allFireExtinguished = true;
            Debug.Log("All fires have been extinguished!");
        }
    }

    // Detect when smoke particles hit the fire
    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Smoke") && !isExtinguished)
        {
            // Extinguish the fire
            _fireParticleSystem.Stop();
            extinguished++;
            isExtinguished = true;
            Debug.Log("Fire extinguished!");
        }
    }

    // Detect when the player touches the fire (using the box collider)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            endGamePrompt.SetActive(true);
            TextMeshProUGUI endGameText = endGamePrompt.GetComponentInChildren<TextMeshProUGUI>();

            if (endGameText != null)
            {
                endGameText.text = "Yikes! You got roasted!";
            }

            checkList.SetActive(false);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}