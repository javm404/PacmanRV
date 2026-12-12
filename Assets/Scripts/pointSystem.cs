using UnityEngine;
using System.Collections.Generic;

public class pointSystem : MonoBehaviour
{
    public static int totalPoints = 0;
    public static List<Transform> points = new List<Transform>();
    public Transform pointsParent;
    public scoreCount scoreCount; // to fetch scoreCount UpdateScoreCounter() method
    public TreeBlossoms treeBlossoms;
    int index;
    bool invert;
    void Start()
    {
        index = 0;
        totalPoints = 0;
        // reset score
        scoreCount.score = 0;
        scoreCount.UpdateScoreCounter();
	    points.AddRange(pointsParent.GetComponentsInChildren<Transform>());
    }
    void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Point")){
            totalPoints ++;
            scoreCount.score += 100;
            scoreCount.UpdateScoreCounter();
	        points.Remove(collision.gameObject.transform); // remove touched point from list
            Destroy(collision.gameObject.transform.parent.gameObject); // THEN destroy it
            //Debug.Log("Point hit! Total points: "+totalPoints);
            if(invert){
                index -= 1;
                if(index <= 0){
                    invert = false;
                }
            }else{
                index += 1;
                if(index >= 3){
                    invert = true;
                }
            }
            AudioManager.instance.playSFX(AudioManager.instance.pointPickups[index], null);
            if(totalPoints == 10)
            {
                treeBlossoms.Spawn();
            } 
            else if(totalPoints == 50)
            {
                treeBlossoms.Spawn();
            } 
            else if(totalPoints == 100)
            {
                treeBlossoms.Spawn();
                treeBlossoms.Spawn();
            }
        }
    }
}
