using UnityEngine;
using System.Collections.Generic;

public class pointSystem : MonoBehaviour
{
    public static int pointCount = 0;
    public static int totalPoints;
    public static List<Transform> points = new List<Transform>();
    public Transform pointsParent;
    public scoreCount scoreCount; // to fetch scoreCount UpdateScoreCounter() method
    public TreeBlossoms treeBlossoms;
    bool scoreLock1 = false;
    bool scoreLock2 = false;
    bool scoreLock3 = false;
    int index;
    bool invert;
    void Start()
    {
        index = 0;
        pointCount = 0;
        totalPoints = 0;
        // reset score
        scoreCount.score = 0;
        scoreCount.UpdateScoreCounter();
        points.Clear();
	    points.AddRange(pointsParent.GetComponentsInChildren<Transform>());
        foreach(Transform point in pointsParent)
        {
            totalPoints += 1;
        }
        Debug.Log(totalPoints);
    }
    void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Point")){
            pointCount += 1;
            scoreCount.score += 100;
            scoreCount.UpdateScoreCounter();
	        points.Remove(collision.gameObject.transform); // remove touched point from list
            Destroy(collision.gameObject.transform.parent.gameObject); // THEN destroy it
            //Debug.Log("Point hit! Total points: "+pointCount);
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
            if(scoreCount.score > 1000 && scoreLock1 == false)
            {
                treeBlossoms.Spawn();
                scoreLock1 = true;
            } 
            else if(scoreCount.score > 5000 && scoreLock2 == false)
            {
                treeBlossoms.Spawn();
                scoreLock2 = true;
            } 
            else if(pointCount >= totalPoints / 2 && scoreLock3 == false)
            {
                scoreLock3 = true;
                treeBlossoms.Spawn();
                treeBlossoms.Spawn();
            }

            if(scoreLock1 == true && deathBehaviour.respawning == true)
            {
                scoreLock1 = false;
                scoreLock2 = false;
            }
        }
    }
}
