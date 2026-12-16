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
    public AudioSource alarmSouce;
    private Coroutine clockLoop;
    private bool alarmLock;
    // END OF VARIABLES
    
    public override void Start()
    {
        quirkMaterial = pinkQuirkMaterial;
        tackleCount = tackleDelay; 
        speedModifier = speed;
        base.Start();
        if(tickSource != null)
        {
            tickSource.outputAudioMixerGroup = AudioManager.instance.sfxGroup;
        }
    }
    public override void Update()
    {
        // DEFINE MISSION LOGIC
        base.Update();
        // individual thinking:
        if(!beingPulled && !tagged && mission == PacmanMove.centerAxis) // instead of chasing eye, chase a couple of nodes ahead
        {
            mission = findNearestNode(PacmanMove.centerAxis+PacmanMove.pacmanRb.linearVelocity.normalized * 80).transform.position;
            if(Vector3.Distance(transform.position, PacmanMove.centerAxis) <= 40.0f){ // very close, go spot on
                mission = PacmanMove.centerAxis;
            } else if(Vector3.Distance(transform.position, PacmanMove.centerAxis) >= 200.0f){ // very far, predict further
                mission = findNearestNode(PacmanMove.centerAxis+PacmanMove.pacmanRb.linearVelocity.normalized * 400).transform.position;
            }
        }
        // check if airbone (clock needs to be less sensitive)
        if(transform.position.y < 50.0f){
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
        // Individuality
        // *default attack behaviour (go straight towards eye when close enough)
        // trigger tackling ability
        if(airbone == true && !tagged && !gameController.over && !deathBehaviour.respawning && !idle){
            state = ghostState.tackling;
        }
        if(state == ghostState.tackling && transform.position.y < 120f)
        {
            rb.AddForce(Vector3.down * gravityStrength * -10f, ForceMode.Acceleration);
        }
        // keep clock grounded when slow
        if(currentClockPhase == clockPhase.slowdown){
            rb.AddForce(Vector3.down * gravityStrength * 5f, ForceMode.Acceleration);
        }
        // clock timer quirk
        if(!deathBehaviour.respawning && !tagged && currentClockPhase != clockPhase.alarm){
            if(Vector3.Distance(transform.position, PacmanMove.centerAxis) < 45f && !tagged && !beingPulled)
            {
                // close to pacman slowdown
                clockTimer = clockTime;
                Time.timeScale = 0.54f;
                AudioManager.instance.sfxSource.pitch = Time.timeScale;
                AudioManager.instance.musicSource.pitch = Time.timeScale;
                speedModifier = 300;
                nextPhase = clockPhase.slowdown;
            } else if(clockTimer > 0) {
                // countdown
                clockTimer -= Time.deltaTime;
                speedModifier = 300;
                nextPhase = clockPhase.ticking;
                Time.timeScale = 1f;
                AudioManager.instance.sfxSource.pitch = Time.timeScale;
                AudioManager.instance.musicSource.pitch = Time.timeScale;
            } else {
                // chase pacman VERY fast
                Time.timeScale = 1f;
                AudioManager.instance.sfxSource.pitch = Time.timeScale;
                AudioManager.instance.musicSource.pitch = Time.timeScale;
                speedModifier = 1000;
                nextPhase = clockPhase.speedup;
            }
        } else {
            Time.timeScale = 1f;
            AudioManager.instance.sfxSource.pitch = Time.timeScale;
            AudioManager.instance.musicSource.pitch = Time.timeScale;
            speedModifier = 450;
        }
        // guarantee that time goes back to normal:
        if(currentClockPhase != clockPhase.slowdown && currentClockPhase != clockPhase.speedup){
            Time.timeScale = 1f;
        }
	
        // SFX
        if(state == ghostState.tackling && !alarmLock){
            if(clockLoop == null){
                clockLoop = AudioManager.instance.playSFXLoop(AudioManager.instance.clockAlarm, alarmSouce);
            }
            alarmLock = true;
            currentClockPhase = clockPhase.alarm;
        } else if(state != ghostState.tackling){
            AudioManager.instance.stopSFXLoop(clockLoop, alarmSouce);
            clockLoop = null;
            alarmLock = false;
            if(currentClockPhase == clockPhase.alarm){
                currentClockPhase = clockPhase.none;
            }
        }
        // clock tick sfx
        if(nextPhase != currentClockPhase && state != ghostState.tackling){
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
        // clock alarm sfx
        if(state == ghostState.tackling && airbone == true && Vector3.Distance(transform.position, PacmanMove.centerAxis) > 20f && deathBehaviour.respawning == false && !tagged){
            if(tackleCount > 0){
                direction = Vector3.zero;
                tackleCount -= Time.deltaTime;
            } else {
                direction = PacmanMove.centerAxis - transform.position;
                rb.AddForce(direction.normalized * 140f, ForceMode.Impulse); // move ghost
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

}
