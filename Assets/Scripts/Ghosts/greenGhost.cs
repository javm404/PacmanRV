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
    // END OF VARIABLES

    public override void Start()
    {
        quirkMaterial = greenQuirkMaterial;
        base.Start();
    }
    public override void Update()
    {
        // GREEN GHOST MISSION LOGIC
        if(trgtPoint == null || Vector3.Distance(transform.position, mission) < 30f)
        {
            trgtPoint = pointSystem.points[Random.Range(0, pointSystem.points.Count)];
            if(trgtPoint != null && !tagged){	
	    	    mission = findNearestNode(trgtPoint.position).transform.position;
	        }
        }
        base.Update();
        // check if airbone (for some reason if i remove this, green breaks, he cant use base's airbone check)
        if(transform.position.y < 30.0f){
            airbone = false;
            rb.linearDamping = 2f;
        } else {
            airbone = true;
            rb.linearDamping = 0f; // reduce "atrito"
            if(!tagged){
                GetComponentInChildren<Renderer>().material = greenQuirkMaterial; //change texture when thinkin in green logic
            }
        }
        // Debug Lines
        Debug.DrawLine(
            transform.position,
            mission,
            Color.white,
            0.1f,
            false
        );
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        // Individuality
        // No Attack behaviour (flowers don't attack)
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

}
