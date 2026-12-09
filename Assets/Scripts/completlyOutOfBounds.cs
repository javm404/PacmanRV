using UnityEngine;

public class completlyOutOfBounds : MonoBehaviour
{
    void OnTriggerExit(Collider collision)
    {
		Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
		if(collision.gameObject.CompareTag("Player")){
        	rb.position = new Vector3(15.0f , 500.0f, -20.0f);
			Vector3 vel = Vector3.zero;
			vel.x = 0;
			vel.z = 0;        
			rb.linearVelocity = vel;
			deathBehaviour.respawning = true;
			Debug.Log("trigger");
		}
		if(collision.gameObject.CompareTag("Ghost")){
			Debug.Log("Ghost is completly out of bounds!");
       		rb.position = new Vector3(15.0f , 500.0f, -20.0f);
			rb.AddForce(Vector3.down *  1000f, ForceMode.Impulse);
		}
    }

}
