using UnityEngine;

public class powerUp : MonoBehaviour
{
    public float time = 5.0f;
    public float timer;
    public static bool poweredUP = false;
    float count;
    Renderer[] pacmanBody;
    Material[] pastMaterial;
    public Material powerUpMaterial;
    public Light powerUpAura; // drag a Light object (child of Pacman) in Inspector, start disabled
    GameObject[] ghosts; // change ghosts texture (safer here, on Ghosts.cs FixedUpdate would be agressive)
    Material[] ghostsPastMaterial;
    public Material sickGhostMaterial;
    public scoreCount scoreCount; // to fetch scoreCount UpdateScoreCounter() method
    public int multiplier = 2;
    public bool shining = false;
    private float blinkDelay = 0.5f;

    void Start()
    {
        poweredUP = false;
        powerUpAura.enabled = false;
        timer = time;
        pacmanBody = GetComponentsInChildren<Renderer>();
        int index = 0;
        pastMaterial = new Material[pacmanBody.Length]; // add array slots
        foreach (Renderer bodyPart in pacmanBody){
            pastMaterial[index] = bodyPart.material; // add masterial to slot
            index++;
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("PowerUP")){
            //Destroy(collision.gameObject);
            Debug.Log("pacman hit power up!");
            //poweredUP = true;
            //powerUpAura.enabled = true;
            //shining = true;
            //skinUpdate();
        } else if(collision.gameObject.CompareTag("Ghost") && poweredUP){
            // tag ghost as killed
            collision.gameObject.GetComponent<GhostBase>().tagged = true;
        }
    }
    void skinUpdate()
    {
        // change pacman skin
        if(shining){
            // loop through body parts and apply shine textures
            foreach(Renderer bodyPart in pacmanBody){
                bodyPart.material = powerUpMaterial;
            }
            powerUpAura.enabled = true;
        } else if(!shining){
            // loop through body parts and apply past textures
            int i = 0;
            foreach(Renderer bodyPart in pacmanBody){
                bodyPart.material = pastMaterial[i];
                i++;
            }
            powerUpAura.enabled = false;
        }
    }
    void FixedUpdate()
    {
        if(poweredUP && timer > 0.0f) {
            timer -= Time.deltaTime;
            GetComponent<deathBehaviour>().enabled = false;
            // loop through body parts

            // add blink effect when timer ending
            if(timer < 1.5f && blinkDelay < 0.0f){
                if(shining){
                    shining = false;
                } else {
                    shining = true;
                }
                skinUpdate();
                blinkDelay = 0.1f;
            } else {
                blinkDelay -= Time.deltaTime;
            }
        } else if(timer != time){
            poweredUP = false;
            powerUpAura.enabled = false;
            timer = time;
            multiplier = 2;
            GetComponent<deathBehaviour>().enabled = true;
            shining = false;
            skinUpdate();
        }
    }
}
