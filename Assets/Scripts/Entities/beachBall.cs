using UnityEngine;

public class beachBall : MonoBehaviour
{
    public float maxSpeed = 1;
    public Rigidbody rb;
    public float pushForce = 10;

    void FixedUpdate()
    {
        // keep ball's max speed in check
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Ghost"))
        {
            Rigidbody ghostRb = other.GetComponent<Rigidbody>();
            if(ghostRb == null) ghostRb = other.GetComponentInChildren<Rigidbody>();
            Vector3 pushDir = (other.transform.position - transform.position).normalized;
            ghostRb.AddForce(pushDir * pushForce, ForceMode.Impulse);
            AudioManager.instance.playSFX(AudioManager.instance.beachBallBounce, null); // play bounce sound
        }     
    }
    void OnllisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            Rigidbody myRb = GetComponent<Rigidbody>();
            Vector3 pushDir = (collision.gameObject.transform.position - transform.position).normalized;
            Vector3 myPushDir = (transform.position - collision.gameObject.transform.position).normalized;
            rb.AddForce(pushDir*pushForce/2, ForceMode.Impulse);
            myRb.AddForce(myPushDir*pushForce, ForceMode.Impulse);
            AudioManager.instance.playSFX(AudioManager.instance.beachBallBounce, null); // play bounce sound
        }        
    }
}
