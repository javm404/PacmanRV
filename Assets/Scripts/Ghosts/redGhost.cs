using UnityEngine;
using System.Collections.Generic;

public class redGhost : GhostBase
{
    [Header("----- Death Individuality --------------------------------------------------------------------------------------------")]
    public Material redQuirkMaterial;    public GameObject redTrail;
    // Audio related
    public bool screamLock;
    private Coroutine tensionLoop;
    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        // DEFINE MISSION LOGIC
        base.Update();
        
        // DECIDING MODE
        if(state == ghostState.deciding) // go through next step logic
        {
            Node target = findNearestNode(mission); // get closest node to mission(current Target position)
            //Debug.Log(findNearestNode(mission).name);
            targetNode = chooseNextNode(currentNode, target); // choose next node to go towards
            state = ghostState.moving;
        }
        if(targetNode == null)
        {
            state = ghostState.deciding;
        } else {
            direction = (targetNode.transform.position - transform.position).normalized; // if target is at 10 and im at 0, i need to walk 10 steps [target(10) - t.p(0) = 10)
            float disFromWarp = Vector3.Distance(transform.position, targetNode.transform.position);
            if(targetNode.isWarp && disFromWarp > 50){
                direction = (targetNode.transform.position + transform.position).normalized;
            }
        }
        Debug.DrawLine(
            transform.position,
            mission,
            Color.red,
            0.2f,
            false
        );
        // check if airbone
        if(transform.position.y > 30.0f){
            airbone = false;
        } else {
            airbone = true;
        }
    }

    void FixedUpdate()
    {
        // null currentNode fallback
        if(currentNode == null)
        {
            currentNode = findNearestNode(transform.position);
        }

        // Gravity
        if(airbone == true){
            rb.AddForce(Vector3.down * gravityStrength * 2.5f, ForceMode.Acceleration);
        } else if(powerUp.poweredUP && airbone) { // force ghost grounded when sick
            rb.AddForce(Vector3.down * gravityStrength * 80f, ForceMode.Acceleration);
        } else {
            rb.AddForce(Vector3.down * gravityStrength, ForceMode.Acceleration);
        }

        // MOVE MODE
        if(targetNode){
            Vector3 a = transform.position;a.y=0;
            Vector3 b = targetNode.transform.position;b.y=0;
            if(state == ghostState.moving && Vector3.Distance(a, b) < 6.0f){
                state = ghostState.deciding;
                currentNode = targetNode; // reached the target node, change current to target 
                closestDistance = Mathf.Infinity; // reset closest distance
            }
            else if(state == ghostState.moving)
            {
                rb.AddForce(direction * speed, ForceMode.Force); // move ghost
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed

            }
        }

        // Attack behaviour
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) < 38.0f && !tagged && name == "REDghost" && !powerUp.poweredUP)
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
                redTrail.SetActive(false);
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = deadGhostMaterial;
            }
            else if (powerUp.poweredUP)
            {
                redTrail.SetActive(false);
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = sickGhostMaterial;
            }
            else if (state == ghostState.attacking)
            {
                redTrail.SetActive(true);
                GetComponentInChildren<Renderer>().material = redQuirkMaterial;
                // SFX scream
                if(screamLock == false)
                {
                    AudioManager.instance.playSFX(AudioManager.instance.skullChase, null);
                    screamLock = true;
                    if(tensionLoop == null){
                        tensionLoop = AudioManager.instance.playSFXLoop(AudioManager.instance.skullTension, loopSource);
                    }
                } 
            }
            else
            {
                redTrail.SetActive(true);
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = originalMaterial[r];
            }
        }

        if(state != ghostState.attacking){
            screamLock = false;
            AudioManager.instance.stopSFXLoop(tensionLoop, loopSource); // stop purring
            tensionLoop = null;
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
                rb.AddForce(Vector3.up * 400, ForceMode.Force); // make ghost go upwards when targetNode is behind a wall
            } 
            else if(Vector3.Distance(myPosXZ, trgtPosXZ) > 35.0f){
                rb.AddForce(Vector3.up * 400, ForceMode.Force); // make ghost go upwards when far away enough from targetNode
            }
	    }
        // Fallback for if currentNode is behind a wall
        if(state == ghostState.moving && Physics.Linecast(transform.position, currentNode.transform.position, wallLayer)){
            //Debug.Log("current node is behind a wall, changing reference");	
            currentNode = findNearestNode(transform.position);
            state = ghostState.deciding;
        } 


        // Individuality
        if(state == ghostState.attacking){
            RaycastHit hit;
            if(Physics.Linecast(transform.position, PacmanMove.centerAxis, out hit, wallLayer)){//raycast check
                rb.AddForce(Vector3.up * 750, ForceMode.Force); // move ghost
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

    // respawn logic
    void OnTriggerEnter(Collider other)
    { // is inside spawn
        if(tagged && other.CompareTag("Spawn")){
            countdown = true;
	        outOfSpawn = false;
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
