using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class redGhost : GhostBase
{
    [Header("----- Death Individuality --------------------------------------------------------------------------------------------")]
    public Material redQuirkMaterial;    public GameObject redTrail;
    // Audio related
    public bool screamLock;
    private Coroutine tensionLoop;
    // END OF VARIABLES

    public override void Start()
    {
        base.Start();
        quirkMaterial = redQuirkMaterial;
    }
    public override void Update()
    {
        // DEFINE MISSION LOGIC
        base.Update();
        // Debug Lines
        Debug.DrawLine(
            transform.position,
            mission,
            Color.red,
            0.2f,
            false
        );
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        // Individuality
        // Attack behaviour (more agressive than others)
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) < 40.0f && !tagged && !powerUp.poweredUP)
        {
            state = ghostState.attacking;
            direction = PacmanMove.centerAxis - transform.position;
            rb.AddForce(direction * 17f, ForceMode.Force); // move ghost
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed
        } 
        else if(state == ghostState.attacking) 
        {
            currentNode = findNearestNode(transform.position);//reset current node
            state = ghostState.deciding;
        }
        // Jump wall if close enough to eye
        if(state == ghostState.attacking){
            RaycastHit hit;
            if(Physics.Linecast(transform.position, PacmanMove.centerAxis, out hit, wallLayer)){//raycast check
                rb.AddForce(Vector3.up * 800, ForceMode.Force); // move ghost
            }
        }
        // Handle trail particles showing or not
        if (tagged || powerUp.poweredUP)
        {
            redTrail.SetActive(false);
        }
        else
        {
            redTrail.SetActive(true);
        }

        // SFX
        if(state != ghostState.attacking){
            screamLock = false;
            AudioManager.instance.stopSFXLoop(tensionLoop, loopSource); // toggle tension loop off
            tensionLoop = null;
        } else
        {
            if(screamLock == false)
            {
                // play the scream
                AudioManager.instance.playSFX(AudioManager.instance.skullChase, null);
                screamLock = true;
                // toggle tension loop
                if(tensionLoop == null)
                {
                    tensionLoop = AudioManager.instance.playSFXLoop(AudioManager.instance.skullTension, loopSource);
                }
            }
        }

        // DEBUG
        Debug.DrawLine(
            transform.position,
            transform.position+direction,
            Color.white,
            0.1f,
            false
        );
       	if(targetNode != null){
            Debug.DrawLine(
        	    currentNode.transform.position,
        	    targetNode.transform.position,
        	    Color.blue,
        	    0.1f,
        	    false
        	);
	    }
    }

}
