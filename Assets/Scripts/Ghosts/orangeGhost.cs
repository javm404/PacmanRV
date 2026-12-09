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
        base.Start();
    }

    public override void Update()
    {
        // DEFINE MISSION LOGIC AND PLACE
        base.Update();
        // individual thinking:
        if(retreating) // go to retreat spot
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

        // Back off behaviour
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) < 45.5f && !tagged && !powerUp.poweredUP && !retreating && !hissLock){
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

        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) >= 110.0f && hissLock == true){
            hissLock = false;
        }

        // In FixedUpdate() - replace the texture fade + state blocks with this:
        if (tagged && countdown)
        {
            transition += Time.fixedDeltaTime / reviveTime;
            float t = Mathf.Clamp01(transition);

            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                Material mat = new Material(deadGhostMaterial);
                Color c = Color.Lerp(deadGhostMaterial.color, originalMaterial[r].color, t);
                c.a = Mathf.Lerp(0.35f, 1.0f, t);

                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", c);
                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", c);

                r.material = mat;
            }
        }
        else
        {
            transition = 0f;

            if (tagged)
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = deadGhostMaterial;
            }
            else if (powerUp.poweredUP)
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = sickGhostMaterial;
            }
            else
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = originalMaterial[r];
            }
        }
	

        // respawn logic 
        if(countdown && tagged && timeLeft > 0.0f){
            timeLeft -= Time.deltaTime;
        } else if(tagged && countdown){
            timeLeft = reviveTime;
            countdown = false;
            tagged = false;
        }
        if(outOfSpawn && state == ghostState.deciding){
            currentNode = findNearestNode(transform.position);

        }
        // Fallback for if targetNode is behind a wall
        if(targetNode){
            Vector3 myPosXZ = transform.position; myPosXZ.y = 0;
            Vector3 trgtPosXZ = targetNode.transform.position; trgtPosXZ.y = 0;
            RaycastHit hit2;
            if(state == ghostState.moving && Physics.Linecast(transform.position, targetNode.transform.position, out hit2, wallLayer)){
                Debug.Log(targetNode.name+" targetNode behind a wall! Im "+name);
                rb.AddForce(Vector3.up * 300, ForceMode.Force); // move up ghost
            } 
            else if(Vector3.Distance(myPosXZ, trgtPosXZ) > 45.0f){
                rb.AddForce(Vector3.up * 300, ForceMode.Force); // move up ghost
            }
	    }
        // Fallback for if currentNode is behind a wall
        if(state == ghostState.moving && Physics.Linecast(transform.position, currentNode.transform.position, wallLayer)){
            Debug.Log("current node is behind a wall, changing reference");	
            currentNode = findNearestNode(transform.position);
            state = ghostState.deciding;
        } 


        // Individuality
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
        if(closestSpot){
            Debug.DrawLine(
                transform.position,
                closestSpot.position,
                Color.white,
                0.05f,
                false
            );
        }
        // retreat logic
        if (retreating && retreatCount < retreatAmnt && inRetreat){
            retreatCount += Time.deltaTime;
        } else if(retreating && retreatCount >= retreatAmnt){
            inRetreat = false;
            retreating = false;
            retreatCount = 0;
            state = ghostState.deciding;
        }
        // Retreat SFX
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
    }

    // respawn logic
    void OnTriggerEnter(Collider other)
    { // is inside spawn
        if(tagged && other.CompareTag("Spawn")){
            countdown = true;
	        outOfSpawn = false;
        }
        if(other.CompareTag("OrangeSpot") && retreating){
            retreatCount = 0;
            inRetreat = true;
            
        }

        if(!tagged && other.CompareTag("Player")){
            AudioManager.instance.playSFX(AudioManager.instance.catHit, null);
        }
    }
    void OnTriggerExit(Collider other)
    { // exited spawn
        if(tagged && other.CompareTag("Spawn")){
            //Debug.Log("Respawn canceled");
            countdown = false;
            timeLeft = reviveTime;
            state = ghostState.deciding;
            outOfSpawn = true;

        }
    }
}
