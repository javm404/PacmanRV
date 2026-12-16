using UnityEngine;
using UnityEngine.UI;

public class miniSun : MonoBehaviour
{
    private Vector3 direction;
    public Collider holeCollider;
    public Material dimmerMaterial;
    private Renderer rend;
    private int yum = 2;
    public AudioSource loopSource;

    void Awake()
    {
        AudioManager.instance.playSFX(AudioManager.instance.miniShunChorus, null);
    }

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        // start sun ambiance
        // need to also stop it somehow
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Yum!! "+yum);
        if (collision.gameObject.CompareTag("Ghost"))
        {
            AudioManager.instance.playSFX(AudioManager.instance.miniSunBurn, null);
            if(collision.gameObject.GetComponent<GhostBase>().tagged == false)
            {
                // destroy whiteHole after hitting 2 entities
                if(yum == 1){
                    Destroy(gameObject);
                } 
                else
                {
                    yum -= 1;
                    rend.material = dimmerMaterial;
                }
                // tag entity
                collision.gameObject.GetComponent<GhostBase>().tagged = true;
        }
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ghost"))
        {
            if(other.GetComponent<GhostBase>().tagged == false)
            {
                Debug.Log("Ghost is inside bound, pull them in!");
                other.GetComponent<GhostBase>().beingPulled = true;
                direction = holeCollider.bounds.center - other.transform.position; // define pull direction
                other.attachedRigidbody.MovePosition(other.attachedRigidbody.position + direction.normalized * 15 * Time.fixedDeltaTime); // apply pulling
                if (other.attachedRigidbody.linearVelocity.magnitude > 5)
                {
                    other.attachedRigidbody.linearVelocity = other.attachedRigidbody.linearVelocity.normalized * 5; // cap max speed
                }        
            }
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ghost"))
        {
            other.GetComponent<GhostBase>().beingPulled = false;
        }
    }
}