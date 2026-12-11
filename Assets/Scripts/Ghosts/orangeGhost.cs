using UnityEngine;
using System.Collections.Generic;
using Unity.Collections.Tests.CoreCLR.TestJobs;

public class orangeGhost : GhostBase
{
    [Header("----- Cat Individuality ------------------------------------------------------------------------")]
    public Material orangeQuirkMaterial;
    public Node[] cornerNodes;
    Transform closestSpot;
    public float retreatCount = 0f;
    public float retreatAmnt = 3.0f;
    public bool inRetreat = false;
    public bool retreating = false;
    private Coroutine purrLoop;
    public bool meowLock;
    public bool hissLock;
    // END OF VARIABLES

    public override void Start()
    {
        quirkMaterial = orangeQuirkMaterial;
        base.Start();
    }
    public override void Update()
    {
        // DEFINE MISSION LOGIC AND PLACE
        base.Update();
        // individual thinking:
        if(retreating && !tagged) // go to retreat spot
        { 
            missionOverridden = "retreating";
            if(closestSpot){
                mission = closestSpot.position;
            } else {
                mission = personalCorner.transform.position;
            }
        } 
        else
        {
            missionOverridden = null;
        }
        // Debug lines
        Debug.DrawLine(
            transform.position,
            mission,
            Color.orange,
            0.1f,
            false
        );
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        // INDIVIDUALITY
        //back off behaviour
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) < 45f && !tagged && !beingPulled && !hissLock){
            state = ghostState.attacking;
            direction = transform.position - PacmanMove.centerAxis;
            rb.AddForce(direction * 250f, ForceMode.Force); // move ghost
            if(!hissLock && !deathBehaviour.respawning && !tagged){
                AudioManager.instance.playSFX(AudioManager.instance.catHiss, null);
                hissLock = true;
            }
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed
        } else if(state == ghostState.attacking) {
            currentNode = findNearestNode(transform.position);//reset current node
            state = ghostState.deciding;
        }
        //retreat check
        float minDist = Mathf.Infinity;
        if(Vector3.Distance(transform.position, PacmanMove.centerAxis) < 55f)
        {
            Debug.Log("Invaded personal space!");
            // evaluate closest border spot
            if(closestSpot){
                mission = closestSpot.position;
            }
            foreach (Node spot in cornerNodes)
            {
                float dist = Vector3.Distance(transform.position, spot.transform.position);
                if(dist < minDist)
                {
                    minDist = dist;
                    closestSpot = spot.transform;
                }
            }
            // define closest as mission
            if(!retreating){
                mission = closestSpot.position;
            }
            retreating = true;
        }
        //retreat logic
        if (retreating && retreatCount < retreatAmnt && inRetreat){
            retreatCount += Time.deltaTime;
        } else if(retreating && retreatCount >= retreatAmnt){
            inRetreat = false;
            retreating = false;
            retreatCount = 0;
            state = ghostState.deciding;
        }
        
        //SFX
        if(inRetreat){
            if(purrLoop == null){
                purrLoop = AudioManager.instance.playSFXLoop(AudioManager.instance.catPurr, loopSource);
            }
            meowLock = false;
        } else if(!meowLock){
            AudioManager.instance.stopSFXLoop(purrLoop, loopSource); // stop purring
            purrLoop = null;
            AudioManager.instance.playSFX(AudioManager.instance.catMeow, null); // meow
            meowLock = true;
        }
        //hiss sound lock toggle
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) >= 110.0f && hissLock == true){
            hissLock = false;
        }

        // DEBUG
        Debug.DrawLine(
            transform.position,
            transform.position+direction*2,
            Color.red,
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
        if(closestSpot)
        {
            Debug.DrawLine(
                transform.position,
                closestSpot.position,
                Color.white,
                0.05f,
                false
            );
        }
    }

    // respawn logic
    public override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        // check if inside retreat
        if(other.CompareTag("OrangeSpot") && retreating){
            retreatCount = 0;
            inRetreat = true;
        }
        // check if bumped with player
        if(!tagged && other.CompareTag("Player")){
            AudioManager.instance.playSFX(AudioManager.instance.catHit, null);
        }
    }

}
