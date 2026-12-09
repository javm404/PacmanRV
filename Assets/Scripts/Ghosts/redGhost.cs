using UnityEngine;
using System.Collections.Generic;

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
