using UnityEngine;
using System.Collections.Generic;
using Unity.Hierarchy.Editor;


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
    public enum ghostState { deciding, moving, attacking, tackling };
    [Header("---- Current State ----------------------------------------------------------------------------------")]
    public ghostState state;
    public Vector3 mission;
    public Vector3 direction;
    public bool airbone;
    [Header("Revive related:")]
    public bool tagged = false;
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

    // other other
    public bool outOfSpawn = false;
    public Node currentNode;
    public Node targetNode;
    public float closestDistance = Mathf.Infinity;

    // debug 
    public bool pinged;

    // CUSTOM METHODS: (Node traverssal related)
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
    }

    public virtual void Update()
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
        else if(!powerUp.poweredUP && !tagged && entity !="bouquet") // feeling good, lets chase pacman
        {
            mission = PacmanMove.centerAxis;
        }
        else if(powerUp.poweredUP) // feeling spooked, pacman is powered up
        {
            Vector3 awayDirection = (transform.position - pacman.position).normalized;
            mission = transform.position + awayDirection * 50f;
        }

    }
}