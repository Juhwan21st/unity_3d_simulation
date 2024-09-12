using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extinguish : MonoBehaviour
{
    [SerializeField] 
    public ParticleSystem _fireParticleSystem;

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Smoke"))
        {
            _fireParticleSystem.Stop();
        }

        if (other.CompareTag("Player"))
        {
            // Implement end game logic here
        }
    }
}
