using UnityEngine;

public class PartController : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float jumpForce = 4f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0f, moveZ) * moveSpeed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered trigger zone: " + other.gameObject.name);
        GetComponent<Renderer>().material.color = Color.green;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Exited trigger zone: " + other.gameObject.name);
        GetComponent<Renderer>().material.color = Color.white;
    }
}