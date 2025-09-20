using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public float jumpForce = 7f;
    private Rigidbody rb;
    private Renderer rend;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Куб врізався у перешкоду!");
            rend.material.color = Color.red;
        }
        else if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Куб стоїть на землі");
            isGrounded = true;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rend.material.color = Color.white;
        }
    }
}
