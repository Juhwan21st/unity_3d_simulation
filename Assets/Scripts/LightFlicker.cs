using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light spotLight; 
    public AudioSource warningSound;
    public GameObject endGamePrompt;

    public float flickerInterval = 0.5f; 
    private bool isFlickering = true;  // Assume flickering should be on by default

    // Start is called before the first frame update
    void Start()
    {
        warningSound = GetComponent<AudioSource>();

        if (spotLight != null)
        {
            StartCoroutine(FlickerLight());
        }
    }

    void Update()
    {
        if (endGamePrompt.activeInHierarchy && isFlickering)  // Check if end game prompt is active and light is flickering
        {
            isFlickering = false;  // Stop the flickering
            StopFireSound();
        }
    }

    private void StopFireSound()
    {
        if (warningSound.isPlaying)
        {
            warningSound.Stop();
        }
    }

    IEnumerator FlickerLight()
    {
        while (isFlickering)
        {
            spotLight.enabled = !spotLight.enabled; // Toggle light on/off
            yield return new WaitForSeconds(flickerInterval);

            if (!warningSound.isPlaying && spotLight.enabled)
            {
                warningSound.Play();
            }
        }
        spotLight.enabled = false; // Ensure light is turned off when flickering stops
    }
}