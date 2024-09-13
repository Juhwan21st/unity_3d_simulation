using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonController : MonoBehaviour
{

    [Header("Movement Speeds")]
    [SerializeField] private float walkSpeed = 5.0f;

    [Header("Look Sensitivity")]
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float upDownRange = 80.0f;

    [Header("Input Customization")]
    [SerializeField] private string horizontalMoveInput = "Horizontal";
    [SerializeField] private string verticalMoveInput = "Vertical";

    [SerializeField] private string MouseXInput = "Mouse X";
    [SerializeField] private string MouseYInput = "Mouse Y";

    [Header("Footstep Sound")]
    public AudioClip footstepSound; // default sound
     public AudioClip footstepSoundRug; // rug sound
    private AudioSource audioSource;
    private bool isWalking = false; 
    private bool isOnRug = false;


    private Camera mainCamera;
    private float verticalRotation;
    private CharacterController characterController;

    // Start is called before the first frame update
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleRotation();

        // Check for directional input (WASD or arrow keys)
        if ((Input.GetAxis(horizontalMoveInput) != 0 || Input.GetAxis(verticalMoveInput) != 0) && !isWalking)
        {
            StartCoroutine(PlayFootstepSound());
        }
        else if (Input.GetAxis(horizontalMoveInput) == 0 && Input.GetAxis(verticalMoveInput) == 0 && isWalking)
        {
            StopAllCoroutines();
            audioSource.Stop();
            isWalking = false;
        }
    }

    void HandleMovement()
    {
        float verticalSpeed = Input.GetAxis("Vertical") * walkSpeed;
        float horizontalSpeed = Input.GetAxis("Horizontal") * walkSpeed;

        Vector3 speed = new Vector3 (horizontalSpeed, 0, verticalSpeed);
        speed = transform.rotation * speed;
        characterController.SimpleMove(speed);
    }

    void HandleRotation(){
        float mouseXRotation = Input.GetAxis(MouseXInput) * mouseSensitivity;
        transform.Rotate(0, mouseXRotation, 0 );
        
        verticalRotation -= Input.GetAxis(MouseYInput) * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -upDownRange, upDownRange);
        mainCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }

    IEnumerator PlayFootstepSound()
    {
        isWalking = true;
        while (isWalking)
        {
            if (isOnRug)
            {
                audioSource.PlayOneShot(footstepSoundRug);
                yield return new WaitForSeconds(footstepSoundRug.length); 
            }
            else
            {
                audioSource.PlayOneShot(footstepSound);
                yield return new WaitForSeconds(footstepSound.length);
            }    
        }
    }

    private void OnTriggerEnter(Collider other)
         {
            if (other.CompareTag("Rug"))
            {
                Debug.Log("Entered Rug Area");
                isOnRug = true;
            }
         }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Rug"))
            {
                Debug.Log("Exited Rug Area");
                isOnRug = false;
            }
        }
}
