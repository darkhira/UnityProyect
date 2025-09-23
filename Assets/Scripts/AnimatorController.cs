using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class AnimatorController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private float walkSpeed = 0.1f;
    private float jumpSpeed = 0.0f;
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Caminar
        float velocityX = Math.Abs(rb.linearVelocity.x);
        if (velocityX > walkSpeed)
        {
            animator.SetBool("Walk", true);
        }
        else
        {
            animator.SetBool("Walk", false);
        }
        //Saltar
        float velocityY = Math.Abs(rb.linearVelocity.y);
        if (velocityY > jumpSpeed)
        {
            animator.SetBool("Jump", true);
        }
        else
        {
            animator.SetBool("Jump", false);
        }
        //Sprintar
        if (Input.GetKey(KeyCode.LeftShift) && velocityX > walkSpeed)
        {
            animator.SetBool("Sprint", true);
        }
        else
        {
            animator.SetBool("Sprint", false);
        }
        //Agacharse
        if (Input.GetKey(KeyCode.LeftControl) && velocityX < walkSpeed)
        {
            animator.SetBool("Crouch", true);
        }
        else
        {
            animator.SetBool("Crouch", false);
        }
    }
}
