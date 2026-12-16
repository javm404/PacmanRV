using UnityEngine;

public class seeThroughLogic : MonoBehaviour
{
    public GameObject camera;
    public GameObject closeCamera;
    public GameObject target;
    public Transform opacityBall;
    public LayerMask[] wallLayers;
    private float s = 0;
    private bool unseen;
    void Update()
    {
        RaycastHit hit;
        // does the line (between camera and player) get intercepted by a wall?
	unseen = false;
        foreach(LayerMask wallLayer in wallLayers){
            if (closeCamera.activeInHierarchy)
            {
                if(Physics.Linecast(closeCamera.transform.position, target.transform.position, out hit, wallLayer))
                {
                    unseen = true;
		    break;
                } 
            }
            else
            {
                if(Physics.Linecast(camera.transform.position, target.transform.position, out hit, wallLayer))
                {
                    unseen = true;
		    break;
                } 
            }
        }
        if (unseen)
        {
            Debug.Log("Player is not visible");
            if(s < 30)
            {
                s += 40f * Time.fixedDeltaTime;
            }
            transform.localScale = new Vector3(s,s,s);
            opacityBall.localScale = new Vector3(s,s,s);
        } 
        else
        {
            Debug.Log("Player is visible");
            if(s > 0)
            {
                s -= 40f * Time.fixedDeltaTime;
            }
            transform.localScale = new Vector3(s,s,s);
            opacityBall.localScale = new Vector3(s,s,s);
        }
    }
}
