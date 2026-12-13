using UnityEngine;

public class seeThroughLogic : MonoBehaviour
{
    public GameObject camera;
    public GameObject target;
    public LayerMask[] wallLayers;
    private float s = 0;
    private bool unseen;
    void Update()
    {
        RaycastHit hit;
        // does the line (between camera and player) get intercepted by a wall?
        foreach(LayerMask wallLayer in wallLayers){
            if(Physics.Linecast(camera.transform.position, target.transform.position, out hit, wallLayer))
            {
                // if so, scale the sphere up!
                unseen = true;
            } 
            else
            {
                unseen = false;
            }
        }
        if (unseen)
        {
            Debug.Log("Player is not visible");
            if(s < 30)
            {
                s += 30f * Time.fixedDeltaTime;
            }
            transform.localScale = new Vector3(s,s,s);
        } 
        else
        {
            Debug.Log("Player is visible");
            if(s > 0)
            {
                s -= 30f * Time.fixedDeltaTime;
            }
            transform.localScale = new Vector3(s,s,s);
        }
    }
}
