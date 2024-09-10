using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Xml.Schema;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10.0f;

    private Rigidbody rb;
    private Vector3 moveInput;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Hello Unity!");

        rb = GetComponent<Rigidbody>();
    }

    private void OnMove(InputValue movementValue)
    {
        // Function body
        Vector2 movementVector = movementValue.Get<Vector2>();
        moveInput = new Vector3(movementVector.x, 0.0f, movementVector.y);
    }


    private void Update()
    {
    }

    private void FixedUpdate()
    { 
        rb.AddForce(moveInput * moveSpeed);
    }

}
