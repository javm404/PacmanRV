using UnityEngine;
using System.Collections.Generic;

public class greenGhost : GhostBase
{
    Node target;
    Node node;
    public bool retreating = false;
    public Transform trgtPoint;

    [Header("----- Bouquet Individuality -------------------------------------------------------------------")]
    public Material greenQuirkMaterial;

    public override void Start()
    {
        base.Start();
    }
    public override void Update()
    {
        // GREEN GHOST MISSION LOGIC
        if(trgtPoint == null)
        {
            trgtPoint = pointSystem.points[Random.Range(0, pointSystem.points.Count)];
            if(trgtPoint != null && !tagged){	
	    	    mission = findNearestNode(trgtPoint.position).transform.position;
	        }
        }
        else if(Vector3.Distance(transform.position, mission) < 10f)
        {
            trgtPoint = pointSystem.points[Random.Range(0, pointSystem.points.Count)];
            if(trgtPoint != null && !tagged){	
            	mission = findNearestNode(trgtPoint.position).transform.position;
	        }
        }

        // DEFAULT MISSION LOGIC
        if(deathBehaviour.respawning && !tagged && deathBehaviour.deadOnStart == true)
        {
            mission = personalCorner.position;
        }
        else if(tagged) // died, back to spawn
        {
            mission = spawn.position;
        } 

        // DECIDING MODE
        if(state == ghostState.deciding) // go through next step logic
        {
            target = findNearestNode(mission); // get closest node to mission(current Target position)
            //Debug.Log(findNearestNode(mission).name);
            currentNode = findNearestNode(transform.position);
            targetNode = chooseNextNode(currentNode, target); // choose next node to go towards
            state = ghostState.moving;
        }


        if(targetNode == null){ // RE DECIDE if target is null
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
            Color.white,
            0.1f,
            false
        );
	// check if airbone
	if(transform.position.y < 30.0f){
		airbone = false;
        rb.linearDamping = 2f;
	} else {
        //Debug.Log("airbone!");
		airbone = true;
        	rb.linearDamping = 0f; // reduce "atrito"
        	if(!tagged){
			GetComponentInChildren<Renderer>().material = greenQuirkMaterial; //change texture when thinkin in green logic
		}
	}
    }

    void FixedUpdate()
    {
        // Gravity
        if(powerUp.poweredUP && airbone) { // force ghost grounded when sick
                rb.AddForce(Vector3.down * gravityStrength * 80f, ForceMode.Acceleration);
        } else {
                rb.AddForce(Vector3.down * gravityStrength, ForceMode.Acceleration);
        }

        // MOVE MODE
        if(targetNode){
            Vector3 a = transform.position;//a.y=0;
            Vector3 b = targetNode.transform.position;//b.y=0;
            if(state == ghostState.moving && Vector3.Distance(a, b) < 10.0f){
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
        // ATTACK MODE
        //if(trgtPoint){
        //    if(Vector3.Distance(trgtPoint.position, transform.position) < 40.0f && !tagged && !powerUp.poweredUP && state != ghostState.tackling && !retreating){
        //        state = ghostState.attacking;
        //        direction = PacmanMove.centerAxis - transform.position;
        //        rb.AddForce(direction.normalized * 0.1f, ForceMode.Force); // move ghost
        //        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed
        //    } else if(state == ghostState.attacking) {
        //        currentNode = findNearestNode(transform.position);//reset current node
        //        state = ghostState.deciding;
        //    }
        //}
        // texture change
        if (tagged && countdown)
        {
            transition += Time.fixedDeltaTime / reviveTime;
            float t = Mathf.Clamp01(transition);

            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                // Use a per-renderer transparent instance so each child can fade independently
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
                //Debug.Log("target node is behind a wall");	
                rb.AddForce(Vector3.up * 170, ForceMode.Force); // move ghost
            } 
            else if(Vector3.Distance(myPosXZ, trgtPosXZ) > 15.0f && rb.linearVelocity.magnitude < 10f){
                //Debug.Log("target node is far away");	
                rb.AddForce(Vector3.up * 170, ForceMode.Force); // move ghost
            }
	    }
        // Fallback for if currentNode is behind a wall
        if(state == ghostState.moving && Physics.Linecast(transform.position, currentNode.transform.position, wallLayer)){
//Debug.Log("current node is behind a wall, changing reference");	
            state = ghostState.deciding;
        } 


        // Individuality
        if(airbone == true){ // triple green ghost's gravity when thrown upwards
                rb.AddForce(Vector3.down * gravityStrength * 10, ForceMode.Acceleration);
        }
        if(trgtPoint){
            Debug.DrawLine(
                transform.position,
                trgtPoint.position,
                Color.green,
                0.1f,
                false
            );
        }
        // DEBUG
        Debug.DrawLine(
            transform.position,
            transform.position+direction,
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
