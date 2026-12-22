using UnityEngine;

public class completlyOutOfBounds : MonoBehaviour
{
    void OnTriggerExit(Collider collision)
    {
		if(!gameController.over){
			if(collision.gameObject.CompareTag("Player")){
				Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
				rb.position = new Vector3(15.0f , 500.0f, -20.0f);
				Vector3 vel = Vector3.zero;
				vel.x = 0;
				vel.z = 0;        
				rb.linearVelocity = vel;
				deathBehaviour.respawning = true;
				Debug.Log("trigger");
			}
			if(collision.gameObject.CompareTag("Ghost")){
				Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
				Debug.Log("Ghost is completly out of bounds!");
				rb.position = new Vector3(20.0f , 500.0f, -20.0f);
				rb.AddForce(Vector3.down *  1000f, ForceMode.Impulse);
			} 
			else if (collision.gameObject.CompareTag("Spawn"))
			{
				Rigidbody rb = collision.gameObject.GetComponentInChildren<Rigidbody>();
				Debug.Log("Spawn left the map");
				rb.position = new Vector3(15.0f , 450.0f, -20.0f);
			}
			else if(collision.gameObject.CompareTag("Prop"))
			{
				Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
				Debug.Log("Prop "+name+"left the map");
				rb.position = new Vector3(15.0f , 450.0f, -20.0f);
			}
		}
    }

}
