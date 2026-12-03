using UnityEngine;

public class beachBall : MonoBehaviour
{
    public float maxSpeed = 1;
    public Rigidbody rb;

    void FixedUpdate()
    {
        // keep ball's max speed in check
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
    }
}
