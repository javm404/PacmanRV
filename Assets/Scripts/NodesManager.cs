using UnityEngine;
using UnityEditor;

public class NodesManager : MonoBehaviour
{
	Transform[] children;
	static public Node[] allNodes;
	int i = 0;
	void Awake() // if set to Awake red ghost can't move, idk why, but it needs to be in Awake for the Node.cs Script to load properly
				 // if set as Start the new map doesn't load at all (cuz it relies on the Node's self assign neighbor script,
				 // which relies on this script running before it, hence why we need Awake to be called, or for it to be called before Node somehow)
	{
		children = GetComponentsInChildren<Transform>();
		allNodes = GetComponentsInChildren<Node>();
	}	
	
	void OnDrawGizmos()
	{
		if(children == null){
			children = GetComponentsInChildren<Transform>();
		}
		
		// DISPLAY NODES
		//Gizmos.color = Color.orange;
		//foreach(Transform t in children){
		//	if(i == 0){
		//		i+=1;
		//		continue;
		//	} else {
		//		Handles.Label(t.position,t.name);
		//		Gizmos.DrawWireSphere(t.position, 4f);	
		//	}
		//	i+=1;
		//}
		
	}
}
