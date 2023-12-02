using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainController : MonoBehaviour
{
    [SerializeField]
    private GameObject character;
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    float moveSpeed = 1.0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float yInput = Input.GetAxisRaw("Vertical");
        float xInput = Input.GetAxisRaw("Horizontal");
        Vector3 moveDirection = new Vector3(xInput, yInput, 0).normalized;
        transform.position += moveDirection * (moveSpeed * Time.deltaTime);
    }
}
