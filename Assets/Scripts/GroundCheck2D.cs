using UnityEngine;

public class GroundCheck2D : MonoBehaviour
{
    private bool isGrounded = false;
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            Debug.Log("Colision con suelo");
        }

    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("Salio del suelo");
        }
    }
    public bool IsGrounded()
    {
        return isGrounded;
    }
}
