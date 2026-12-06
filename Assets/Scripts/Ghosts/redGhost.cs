using UnityEngine;
using System.Collections.Generic;

public class redGhost : GhostBase
{
    public Transform pacman;
    public Transform spawn;
    public Vector3 mission;
    //private Vector3 target;
    public Rigidbody rb;
    public float speed; 
    public float gravityStrength;
    public float maxSpeed = 80f;
    // REMOVED: public bool tagged = false; (now in GhostBase)
    public float reviveTime = 4.0f;
    public float timeLeft; 
    bool countdown = false;
    Vector3 direction;
    Dictionary<Renderer, Material> originalMaterial = new Dictionary<Renderer, Material>();
    public Material deadGhostMaterial;
    public Material sickGhostMaterial;
    public Material redQuirkMaterial;
    public GameObject redTrail;
    // transition while reviving
    Renderer ghostRend;
    public Material blend;
    public float transition;
    // REMOVED: public enum ghostState { deciding, moving, attacking, tackling } (now in GhostBase)
    public float tackleDelay = 2.5f;
    public float tackleCount;
    public bool airbone;
    // REMOVED: public ghostState state; (now in GhostBase)
    public bool outOfSpawn = false;
    public Node currentNode;
    public Node targetNode;
    float closestDistance = Mathf.Infinity;
    Node node;
    public LayerMask wallLayer;
    public Transform personalCorner;
    public bool screamLock;
    private Coroutine tensionLoop;
    public AudioSource loopSource;
    // Define the ghost's next step with Breadth First Search
    Node chooseNextNode(Node current, Node target) // returns next viable node towards target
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
                    toVisit.Enqueue(neighbour); // add this neighbour to queue
                    popped.Add(neighbour);
                    cameFrom[neighbour] = crrnt; // neighbour Node exists and it came from crrnt
                }
            }
        }
        return null; // fallback, taget is unreachable
    }
    Node findNearestNode(Vector3 missionPosition) // returns closest node to target's position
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
    void Start()
    {
        tackleCount = tackleDelay; 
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
    }

    void Update()
    {
        // DEFINE MISSION LOGIC
        if(deathBehaviour.respawning && !tagged)
        {
            mission = personalCorner.position;
        }
        else if(tagged) // died, back to spawn
        {
            mission = spawn.position;
        } 
        else if(!powerUp.poweredUP && !tagged) // feeling good, lets chase pacman
        {
            mission = PacmanMove.centerAxis;
        }
        else // feeling spooked, pacman is powered up
        {
            Vector3 awayDirection = (transform.position - pacman.position).normalized;
            mission = transform.position + awayDirection * 50f;
        }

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
