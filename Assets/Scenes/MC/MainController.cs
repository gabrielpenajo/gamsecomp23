using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MainController : MonoBehaviour
{

    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    float moveSpeed = 1.0f;
    [SerializeField]
    public GameObject bg;
    [SerializeField]
    private Vector3 _boundSize;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void FixedUpdate() {
        HandleMovement(); 
    }
    private void HandleMovement()
    {
        float yInput = Input.GetAxisRaw("Vertical");
        float xInput = Input.GetAxisRaw("Horizontal");
        Vector3 moveDirection = new Vector3(xInput, yInput, 0).normalized;
        rb.MovePosition(transform.position + moveDirection * (moveSpeed * Time.fixedDeltaTime));
    }
    
    void OnCollisionEnter(Collision collision)
    {
        print("Bati aiai");

    }
}
