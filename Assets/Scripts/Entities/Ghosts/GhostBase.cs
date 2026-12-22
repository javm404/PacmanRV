using UnityEngine;
using System.Collections.Generic;

public class GhostBase : MonoBehaviour
{
    [Header("entity label")]
    public string entity;
    // standart
    [Header("---- Tweaks ---------------------------------------------------------------------------------------")]
    public float speed;
    public float gravityStrength;
    public float maxSpeed;
    public float reviveTime;

    // state machine 
    public enum ghostState { deciding, moving, attacking, tackling};
    [Header("---- Current State ----------------------------------------------------------------------------------")]
    public ghostState state;
    public bool idle;
    public Vector3 mission;
    public Vector3 direction;
    public bool airbone;
    public bool beingPulled = false;
    public Node currentNode;
    public Node targetNode;
    public float closestDistance = Mathf.Infinity;

    [Header("Revive related:")]
    public bool tagged = false;
    public bool outOfSpawn = false;
    public bool countdown = false;
    public float timeLeft;

    [Header("--- Necessary assignments --------------------------------------------------------------------------")]
    public Rigidbody rb;
    public Transform pacman;
    public Transform spawn;
    public Transform personalCorner;
    public Material deadGhostMaterial;
    public Material sickGhostMaterial;
    public LayerMask wallLayer;
    public AudioSource loopSource;

    [Header("---- Other ------------------------------------------------------------------------------------")]

    // texture rendering
    [System.NonSerialized] public Dictionary<Renderer, Material> originalMaterial = new Dictionary<Renderer, Material>();
    public Renderer ghostRend;
    public Material blend;
    public float transition;
    public Material quirkMaterial;
    private float spookedCount = 5f;
    private float spookedCounter;
    private Transform targetPoint;

    // handle mission overrite
    public string missionOverridden = null;

    // revive sfx
    private Coroutine pingRevivng;

    // debug 
    public bool pinged;

    // CUSTOM METHODS: (Node traverssal related) (BFS)
    public Node chooseNextNode(Node current, Node target) // returns next viable node towards target     // Define the ghost's next step with Breadth First Search
    {
        Queue<Node> toVisit = new Queue<Node>(); // create a queue LIST called toVisit
        HashSet<Node> popped = new HashSet<Node>(); // create a HashSet LIST called popped
        Dictionary<Node, Node> cameFrom = new Dictionary<Node, Node>(); // create a Dictionary LIST called cameFrom
        if(current == target){
            return null; // no movement needed, ghost is at target node
        }
	    toVisit.Enqueue(current);
        popped.Add(current); // saw all the neighbours, crrnt node has been visited.
        while (toVisit.Count > 0)
        {
            Node crrnt = toVisit.Dequeue(); // Dequeue() removes the most recent value inside Queue and outputs it, therefore holding it in Node "it")
            if(crrnt == target){
                Node step = target; // set step at the last node (end goal)
                while (cameFrom[step] != current){ // check the links all the way back to current node
                    step = cameFrom[step];
                }
                return step; // return the next step node towards target
            }
            foreach(Transform neighbourTransform in crrnt.neighbors){ // loop through neighbours
                Node neighbour = neighbourTransform.GetComponent<Node>(); // convert Transform into Node
                if(!popped.Contains(neighbour)) // node has not been checked!
                {
                    Debug.DrawLine(crrnt.transform.position, neighbour.transform.position, Color.lightGoldenRodYellow, 1f, false);
                    toVisit.Enqueue(neighbour); // add this neighbour to queue
                    popped.Add(neighbour);
                    cameFrom[neighbour] = crrnt; // neighbour Node exists and it came from crrnt
                }
            }
        }
        return null; // fallback, taget is unreachable
    }

    public Node findNearestNode(Vector3 missionPosition) // returns closest node to target's position     // returns closest node to defined Vector3 position
    {
        Node nearest = null;
        closestDistance = Mathf.Infinity;

        foreach (Node node in NodesManager.allNodes)
        {
            float distance = Vector3.Distance(node.transform.position, missionPosition);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = node;
            }
        }

        return nearest;
    }

    // END OF CUSTOM METHODS

    public virtual void Start() // Base start
    {
        timeLeft = reviveTime;
        // transition
        ghostRend = GetComponentInChildren<Renderer>();
        blend = new Material(GetComponentInChildren<Renderer>().sharedMaterial.shader);        blend.SetFloat("_Surface", 1); // 1 = Transparent
        blend.SetFloat("_Blend", 0);   // 0 = Alpha
        blend.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        blend.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        blend.SetInt("_ZWrite", 0);
        blend.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        blend.renderQueue = 3000;	
        timeLeft = reviveTime;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            originalMaterial[r] = r.material;
        }
        missionOverridden = null;

        // output audio to SFX audioSource
        if(loopSource != null)
        {
            loopSource.outputAudioMixerGroup = AudioManager.instance.sfxGroup;
        }
    }

    public virtual void Update()
    {
        // DEFINE MISSION LOGIC
        if(missionOverridden == null){
            if(idle)
            {
                if(targetPoint == null || Vector3.Distance(transform.position, targetPoint.position) < 40f)
                {
                    targetPoint = pointSystem.points[Random.Range(0, pointSystem.points.Count)];
                }
                if(targetPoint != null) mission = findNearestNode(targetPoint.position).transform.position; 
            }

            else if(deathBehaviour.respawning && !tagged)
            {
                mission = personalCorner.position;
            }
            else if(tagged) // died, back to spawn
            {
                mission = spawn.position;
            } 
            else if(!beingPulled && !tagged && entity !="flowers") // feeling good, lets chase pacman
            {
                mission = PacmanMove.centerAxis;
            }
            else if(beingPulled && entity != "flowers") // feeling spooked, pacman is powered up
            {
                Vector3 awayDirection = (transform.position - pacman.position).normalized;
                mission = transform.position + awayDirection * 50f;
            }
        }
        // HANDLE DECIDING MODE // (next place to go, either node or smth else if airbone)
        if(currentNode == null){currentNode = findNearestNode(transform.position);} // null currentNode fallback

        if(state == ghostState.deciding) 
        { // go through next step logic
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

        // self unspook
        if(beingPulled && spookedCounter < spookedCount)
        {
            spookedCounter += Time.fixedDeltaTime;
        } 
        else
        {
            beingPulled = false;
            spookedCounter = 0f;
        }

        // check if airbone
        if(transform.position.y > 30.0f){
            airbone = false;
        } else {
            airbone = true;
        }
        idle = safeSpace.isSafe;
    }

    public virtual void FixedUpdate()
    {
        // GRAVITY
        if(airbone == true){
            rb.AddForce(Vector3.down * gravityStrength * 4f, ForceMode.Acceleration);
        } else if(beingPulled && airbone) { // force ghost grounded when sick
            rb.AddForce(Vector3.down * gravityStrength * 80f, ForceMode.Acceleration);
        } else {
            rb.AddForce(Vector3.down * gravityStrength, ForceMode.Acceleration);
        }
        // fallback for if too high up
        if(transform.position.y > 600f)
        {
            rb.AddForce(Vector3.down * gravityStrength * 10f, ForceMode.Impulse);
        }

        // MOVE MODE (nodes)
        if(targetNode){
            Vector3 a = transform.position;a.y=0;
            Vector3 b = targetNode.transform.position;b.y=0;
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
        // HANDLE RESPAWN LOGIC
        //outOfSpawn = Vector3.Distance(transform.position, spawn.position) > spawnRadius; // suggestion to make outOfSpawn bool more reliable (OnTriggerExit can fail)
        if(countdown && tagged && timeLeft > 0.0f){
            timeLeft -= Time.deltaTime;
        } else if(tagged && countdown && timeLeft <= 0.0f){
            timeLeft = reviveTime;
            countdown = false;
            tagged = false;
            loopSource.Stop();
            AudioManager.instance.playSFX(AudioManager.instance.respawnDone, null);
        }
        if(outOfSpawn && state == ghostState.deciding){
            currentNode = findNearestNode(transform.position);
        }
        

        // HANDLE TAGGED TEXTURE CHANGE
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
            else if (beingPulled)
            {
                if(entity == "death")
                {
                    GetComponentInChildren<Renderer>().material = sickGhostMaterial;
                } else
                {
                    foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.material = sickGhostMaterial;
                }
            }
            else if ((state == ghostState.tackling && entity == "clock") || (state == ghostState.attacking && entity == "death"))
            {
                GetComponentInChildren<Renderer>().material = quirkMaterial;
            }
            else
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.material = originalMaterial[r];
            }
        }

        // HANDLE WALLBLOCK FALLBACKS
        if(targetNode){ 
            Vector3 myPosXZ = transform.position; myPosXZ.y = 0;
            Vector3 trgtPosXZ = targetNode.transform.position; trgtPosXZ.y = 0;
            RaycastHit hit2;
            if(state == ghostState.moving && Physics.Linecast(transform.position, targetNode.transform.position, out hit2, wallLayer)){
                //Debug.Log(targetNode.name+" targetNode behind a wall! Im "+name);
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
    }

    // respawn countdown start & reset logic
    public virtual void OnTriggerStay(Collider other)
    {
        // check if inside spawn
        if(tagged && other.CompareTag("Spawn")){
            countdown = true;
            if(!loopSource.isPlaying)
            {
                loopSource.clip = AudioManager.instance.respawningEntity;
                loopSource.Play();
            }
	        outOfSpawn = false;
            //Debug.Log("Respawning "+name);
        }
    }
    public virtual void OnTriggerExit(Collider other)
    {
        if(tagged && other.CompareTag("Spawn")){ // exited spawn
            countdown = false;
            timeLeft = reviveTime;
            state = ghostState.deciding;
            outOfSpawn = true;
            loopSource.Stop();
            AudioManager.instance.playSFX(AudioManager.instance.respawnInterrupted, null);
            Debug.Log(name+ "Respawn canceled");
        }
    }
}