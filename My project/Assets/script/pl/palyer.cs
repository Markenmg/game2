using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRockController : MonoBehaviour
{
    public float moveForce = 10f;
    public float maxSpeed = 10f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 force = new Vector3(moveX, 0f, moveZ) * moveForce;

        if (rb.velocity.magnitude < maxSpeed)
        {
            rb.AddForce(force);
        }
    }
}
