using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extinguish : MonoBehaviour
{
    [SerializeField] 
    public ParticleSystem _fireParticleSystem;
    public static bool allFireExtinguished = false;

    private static int allFires;
    private static int extinguished;
    private bool isExtinguished = false;

    void Start()
    {
        allFires = GameObject.FindGameObjectsWithTag("Fire").Length;
        extinguished = 0;
    }

    private void Update()
    {
      if((allFires == extinguished)&& !allFireExtinguished)
        {
            allFireExtinguished = true;
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Smoke") && !isExtinguished)
        {
            _fireParticleSystem.Stop();
            extinguished++;
            isExtinguished = true;
        }

        if (other.CompareTag("Player") && !isExtinguished)
        {
            // Implement end game logic here
        }
    }
}
