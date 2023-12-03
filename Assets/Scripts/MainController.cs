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
    
    [SerializeField] private AudioSource walkSoundEffect;
    
    private bool _walking = false;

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
        if (_walking && !walkSoundEffect.isPlaying)
        {
            walkSoundEffect.Play();
        } else if (!_walking)
        {
            walkSoundEffect.Stop();
        }
    }
    private void HandleMovement()
    {
        float yInput = Input.GetAxisRaw("Vertical");
        float xInput = Input.GetAxisRaw("Horizontal");
        Vector3 moveDirection = new Vector3(xInput, yInput, 0).normalized;
        if (moveDirection != Vector3.zero)
        {
            _walking = true;
        }
        else
        {
            _walking = false;
        }
        
        rb.MovePosition(transform.position + moveDirection * (moveSpeed * Time.fixedDeltaTime));

    }

}
