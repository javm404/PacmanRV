using UnityEngine;
using System.Collections.Generic;

public class Node : MonoBehaviour
{
	public List<Transform> neighbors;
	public bool isWarp = false;
	public bool selfSearch = true;

	void CheckNeighbours()
	{
		foreach(Node node in NodesManager.allNodes)
		{
			if(node != this && Vector3.Distance(transform.position, node.transform.position) < 30f)
			{
				// check if it's behind a wall
				if(Physics.Linecast(transform.position, node.transform.position, out RaycastHit hit)){ // check if collided with something
					if(!hit.collider.CompareTag("Wall")){ // if it's not tagged as a wall, then its fine :)
						neighbors.Add(node.transform);
					}
				} else { // didnt collide with anything
					neighbors.Add(node.transform);
				}
			}
			if(gameObject.name == "MapNode (144)") {
				Debug.DrawLine(transform.position, node.transform.position, Color.yellow, 5f);
			}
		}
	}

	void Start()
	{
		if(selfSearch){
			CheckNeighbours();
		}
	}
}
