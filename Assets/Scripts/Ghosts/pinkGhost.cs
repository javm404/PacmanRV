using UnityEngine;
using System.Collections.Generic;

public class pinkGhost : GhostBase
{
    [Header("----- Clock Individuality -----------------------------------------------------------------------------------")]
    public Material pinkQuirkMaterial;
    public float tackleDelay = 2.5f;
    public float tackleCount;
    // clock clock
    public float clockTime = 8.0f;
    private float clockTimer;
    private float speedModifier;
    private enum clockPhase { none, slowdown, ticking, speedup, alarm};
    private clockPhase currentClockPhase = clockPhase.none;
    clockPhase nextPhase = clockPhase.none;
    // audio related
    public AudioSource tickSource;
    private Coroutine clockLoop;
    private bool alarmLock;
    // END OF VARIABLES
    
    public override void Start()
    {
        tackleCount = tackleDelay; 
        speedModifier = speed;
        base.Start();
    }
    public override void Update()
    {
        // DEFINE MISSION LOGIC
        base.Update();
        // individual thinking:
        if(!powerUp.poweredUP && !tagged && mission == PacmanMove.centerAxis) // instead of chasing eye, chase a couple of nodes ahead
        {
            mission = findNearestNode(PacmanMove.centerAxis+PacmanMove.pacmanRb.linearVelocity.normalized * 40).transform.position;
            if(Vector3.Distance(transform.position, PacmanMove.centerAxis) <= 80.0f){ // very close, go spot on
                mission = PacmanMove.centerAxis;
            } else if(Vector3.Distance(transform.position, PacmanMove.centerAxis) >= 250.0f){ // very far, predict further
                mission = findNearestNode(PacmanMove.centerAxis+PacmanMove.pacmanRb.linearVelocity.normalized * 250).transform.position;
            }
        }


        // check if airbone (clock needs to be less sensitive)
        if(transform.position.y < 60.0f){
            airbone = false;
        } else {
            airbone = true;
        }

        // Debug lines
        Debug.DrawLine(
            transform.position,
            mission,
            Color.purple,
            0.1f,
            false
        );
        Debug.DrawLine(PacmanMove.centerAxis, PacmanMove.centerAxis+PacmanMove.pacmanRb.linearVelocity, Color.pink, 0.1f, false);
    }
    
    public override void FixedUpdate()
    {   
        base.FixedUpdate();

        if(currentClockPhase == clockPhase.slowdown){
            rb.AddForce(Vector3.down * gravityStrength * 5f, ForceMode.Acceleration);
        }

        // Attack behaviour
        if(Vector3.Distance(PacmanMove.centerAxis, transform.position) < 10.0f && !tagged && !powerUp.poweredUP && state != ghostState.tackling){
            state = ghostState.attacking;
            direction = PacmanMove.centerAxis - transform.position;
            rb.AddForce(direction * 10f, ForceMode.Force); // move ghost
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed
        } else if(state == ghostState.attacking) {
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
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = deadGhostMaterial;
            }
            else if (powerUp.poweredUP)
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = sickGhostMaterial;
            }
            else if (state == ghostState.tackling)
            {
                GetComponentInChildren<Renderer>().material = pinkQuirkMaterial;
            }
            else
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = originalMaterial[r];
            }
        }
	
        // SFX
        if(state == ghostState.tackling && !alarmLock){
            if(clockLoop == null){
                clockLoop = AudioManager.instance.playSFXLoop(AudioManager.instance.clockAlarm, loopSource);
            }
            alarmLock = true;
            currentClockPhase = clockPhase.alarm;
        } else if(state != ghostState.tackling){
            AudioManager.instance.stopSFXLoop(clockLoop, loopSource);
            clockLoop = null;
            alarmLock = false;
            if(currentClockPhase == clockPhase.alarm){
                currentClockPhase = clockPhase.none;
            }
        }

       	// respawn logic FixedUpdate
        if(countdown && tagged && timeLeft > 0.0f){
            timeLeft -= Time.deltaTime;
        } else if(tagged && countdown){
            timeLeft = reviveTime;
            countdown = false;
            tagged = false;
        }
        // spot where u are if out of spawn
        if(outOfSpawn && state == ghostState.deciding){
            currentNode = findNearestNode(transform.position);
        }

        // Fallback for if targetNode is behind a wall
        if(targetNode){
            RaycastHit hit2;
            if(state == ghostState.moving && Physics.Linecast(transform.position, targetNode.transform.position, out hit2, wallLayer)){
                Debug.Log(targetNode.name+" targetNode behind a wall! Im "+name);
                pinged = true;
                rb.AddForce(Vector3.up * 400, ForceMode.Force); // move ghost
            } else if(Vector3.Distance(transform.position, targetNode.transform.position) > 35.0f){
                rb.AddForce(Vector3.up * 400, ForceMode.Force); // move ghost
                pinged = true;
            }
        } else
        {
            pinged = false;
        }

        // Individuality
        if(airbone == true && !tagged && gameController.win == false && deathBehaviour.respawning == false){
            rb.AddForce(Vector3.down * gravityStrength * -20f, ForceMode.Acceleration);
            state = ghostState.tackling;
        }

        // clock timer quirk
        if(!deathBehaviour.respawning && !tagged && currentClockPhase != clockPhase.alarm){
            if(Vector3.Distance(transform.position, PacmanMove.centerAxis) < 40f)
            {
                // close to pacman slowdown
                clockTimer = clockTime;
                speedModifier = 400;
                Time.timeScale = 0.70f;
                nextPhase = clockPhase.slowdown;
            } else if(clockTimer > 0) {
                // countdown
                clockTimer -= Time.deltaTime;
                speedModifier = 300;
                nextPhase = clockPhase.ticking;
                Time.timeScale = 1f;
            } else {
                // chase pacman VERY fast
                speedModifier = 1000;
                nextPhase = clockPhase.speedup;
            }
        } else {
            speedModifier = 450;
        }

        if(currentClockPhase != clockPhase.slowdown && currentClockPhase != clockPhase.speedup){
            Time.timeScale = 1f;
        }

        // apply SFX
        if(nextPhase != currentClockPhase){
            if(nextPhase == clockPhase.slowdown && clockTimer == clockTime){
                AudioManager.instance.stopSFX(tickSource);
                AudioManager.instance.playSFX(AudioManager.instance.clockSlowdown, tickSource);
            } 
            else if(nextPhase == clockPhase.speedup){
                AudioManager.instance.stopSFX(tickSource);
                AudioManager.instance.playSFX(AudioManager.instance.clockSpeedUp, tickSource);
            }
            currentClockPhase = nextPhase;
        }
        speed = speedModifier;
        
        if(state == ghostState.tackling && airbone == true && Vector3.Distance(transform.position, PacmanMove.centerAxis) > 20f && gameController.win == false && deathBehaviour.respawning == false && !tagged){
            if(tackleCount > 0){
                direction = Vector3.zero;
                tackleCount -= Time.deltaTime;
            } else {
                direction = PacmanMove.centerAxis - transform.position;
                rb.AddForce(direction * 0.40f, ForceMode.Impulse); // move ghost
            }
        } else if(state == ghostState.tackling) {
            currentNode = findNearestNode(transform.position);
            state = ghostState.deciding;
            tackleCount = tackleDelay;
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
                transform.position,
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
            Debug.Log("Respawn canceled");
            countdown = false;
            timeLeft = reviveTime;
            state = ghostState.deciding;
            outOfSpawn = true;

        }
    }
}
