using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]

public class playercontroller : MonoBehaviour
{
    private Rigidbody2D rb;
    private GroundCheck2D groundCheck;
    private SpriteRenderer sr;

    [Header("Movimiento")]
    public float speed = 5f;
    public float jumpForce = 5f;
    public float velocidadSprint = 10f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        groundCheck = GetComponentInChildren<GroundCheck2D>();
    }

    void Update()
    {
        //Movimiento Horizontal
        float move = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        if (move > 0)
        {
            sr.flipX = true;
        }
        else if (move < 0)
        {
            sr.flipX = false;
        }

        //Salto solo si esta tocando "Ground"
        if (Input.GetKeyDown(KeyCode.Space) && groundCheck.IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            Debug.Log("Saltando...");
        }

        //Correr con shift
        if (Input.GetKey(KeyCode.LeftShift))
        {
            rb.linearVelocity = new Vector2(move * velocidadSprint, rb.linearVelocity.y);
            // Debug.Log("Corriendo...");
        }
        //Agacharse con ctrl
        if (Input.GetKey(KeyCode.LeftControl))
        {
            rb.linearVelocity = new Vector2(move * (speed / 2), rb.linearVelocity.y);
            // Debug.Log("Agachandose...");
        }

        //  //Correr con shift 
        //         if (Input.GetKey(KeyCode.LeftShift))
        // {
        //     rb.linearVelocity = new Vector2(move * speed * 2, rb.linearVelocity.y);
        //     Debug.Log("Corriendo...");
        // } 
    }

}
