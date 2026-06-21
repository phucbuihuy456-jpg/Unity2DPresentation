using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float movespeed;
    public Animator animator;
    public SpriteRenderer renderer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log($"Player move right with speed: {movespeed}");
            rb.linearVelocity = new Vector2(movespeed, rb.linearVelocityY);
            animator.SetBool("isMoving", true);
            renderer.flipX = false;
        }
        if (Input.GetKey(KeyCode.A))
        {
            Debug.Log($"Player move left with speed: {movespeed}");
            rb.linearVelocity = new Vector2 (-movespeed, rb.linearVelocityY);
            animator.SetBool("isMoving", true);
            renderer.flipX = true;
        }
        if(!Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.A))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocityY);
            animator.SetBool("isMoving", false);
        }
    }
}
