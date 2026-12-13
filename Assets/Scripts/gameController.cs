using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class gameController : closeUpCamera
{
    public GameObject pacman;
    public GameObject winText;
    public GameObject tyText;
    public Transform walls;
    public Transform ghosts;
    public Material floorNormal;
    public Material floorWin;
    public Renderer floor;
    private Renderer rend;
    private Material blend;
    public float trans;
    public float mod;
    public float mod2;
    public float mod3;
    public float y;
    public float y2;
    public float y3;
    public float delay = 1.0f;
    public bool shine = false;
    public static bool over = false;
    public GameObject closeCam;
    public GameObject normalCam;
    static public bool closeUp = false;
    public GameObject gameOverText;
    public GameObject optionsWinText;
    public deathBehaviour deathScript;
    public Rigidbody pacmanRb;
    public GameObject powerUps;
    public GameObject points;
    public GameObject invisibleWall;
    static public int ccDir = 0;
    public InputAction closeUpToggleBtn;
    public InputAction Retry;
    public InputAction Exit;
    private bool bellLock;
    //public InputAction ccRotateLeft;
    //public InputAction ccRotateRight;
    public Renderer headRend;
    Material[] hMats;
    void Start()
    {
        y = walls.position.y;
        mod = 0.0f;
        ccDir = 0;
        closeUp = false;
        rend = floor;
        blend = new Material(floorNormal.shader);
        blend.EnableKeyword("_EMISSION");
        trans = 0f;
        winText.SetActive(false);
        tyText.SetActive(false);
	    optionsWinText.SetActive(false);
        closeCam.SetActive(false);
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
	    hMats = headRend.materials;
        bellLock = false;
        over = false;
    }

    public new void Awake()
    {
	    base.Awake();
    	closeUpToggleBtn = InputSystem.actions.FindAction("closeUpToggle");
        Retry = InputSystem.actions.FindAction("Retry");
        Exit = InputSystem.actions.FindAction("Exit");
        //	ccRotateLeft = InputSystem.actions.FindAction("ccRotateLeft");
        //	ccRotateRight = InputSystem.actions.FindAction("ccRotateRight");
    }

    void OnEnable()
    {
    	InputSystem.actions.FindActionMap("Player").Enable();
    }
    void OnDisable()
    {
    	InputSystem.actions.FindActionMap("Player").Disable();
    }

    void Update()
    {
        // close game:
        if(Input.GetKeyDown(KeyCode.Escape) || Exit.WasPerformedThisFrame()){
            SceneManager.LoadScene(0);
        }
        // restart game:
        if(Input.GetKeyDown(KeyCode.R)|| Retry.WasPerformedThisFrame()){
            SceneManager.LoadScene(1);
        }
        // pause game:
        if(Input.GetKeyDown(KeyCode.Space) && Time.timeScale == 0f){
            Time.timeScale = 1f;
        } else if(Input.GetKeyDown(KeyCode.Space) && Time.timeScale == 1f){
            Time.timeScale = 0f;
        }
        // change camera:
        if((Input.GetKeyDown(KeyCode.Tab) && !closeUp) || (closeUpToggleBtn.WasPerformedThisFrame() && !closeUp)){
            closeCam.SetActive(true);
	        normalCam.SetActive(false);
            closeUp = true;
        } else if((Input.GetKeyDown(KeyCode.Tab) && closeUp) || (closeUpToggleBtn.WasPerformedThisFrame() && closeUp)){
            closeCam.SetActive(false);
	        normalCam.SetActive(true);
            closeUp = false;
        }
        // rotate closeup cam
        if(closeUp){
            if(Input.GetKeyDown(KeyCode.Q) || ccRotateLeft.WasPerformedThisFrame()){
		    Debug.Log("Rotate angle Left");
                closeCam.transform.eulerAngles -= new Vector3(0, 90f, 0);
                // position is being changed in closeUpCamera
                ccDir -= 1;
                if(ccDir < 0){
                    ccDir = 3;
                }
            }
            if(Input.GetKeyDown(KeyCode.E) || ccRotateRight.WasPerformedThisFrame()){
		    Debug.Log("Rotate angle Rogjw");
                closeCam.transform.eulerAngles += new Vector3(0, 90f, 0);
                // position is being changed in closeUpCamera
                ccDir += 1;
                if(ccDir > 3){
                    ccDir = 0;
                }
            }
        }
    }
    void FixedUpdate()
    {
        // check win
        if(pointCount.noMorePoints){
            over = true;
            AudioManager.instance.musicSource.clip = AudioManager.instance.whiteNoise;
            pacman.GetComponent<deathBehaviour>().active = false;
            winText.SetActive(true);
            tyText.SetActive(true);
            optionsWinText.SetActive(true);
            invisibleWall.SetActive(false);
            Debug.Log("You won!");
            if(walls.position.y > -80){
                mod += Time.deltaTime / 10;
                y = y - mod;
                // change walls
                Vector3 position = walls.position;
                position.y = y;
                walls.position = position;
            } 
            
            if(delay > 0){
                delay -= Time.deltaTime;
            } else if(trans < 1){
                trans += Time.deltaTime / 5;
                blend.Lerp(floorNormal, floorWin, trans); // fade to win a lil more
                rend.material = blend; // apply the fadeh
                // do the same for the head
                hMats[1] = blend;
                headRend.materials = hMats;
                if(bellLock == false){
                    AudioManager.instance.playSFX(AudioManager.instance.bell, null);
                    Debug.Log("bell sound");
                    bellLock = true;
                }
            }
            // send ghosts out of game
            if(ghosts.position.y < 1800){
                mod2 += Time.deltaTime;
                y2 = y2 + mod2;
                // change ghosts
                Vector3 position = ghosts.position;
                position.y = y2;
                ghosts.position = position;
            } else {
                foreach( Transform g in ghosts.GetComponentsInChildren<Transform>()) {
                    g.gameObject.SetActive(false);
                }
            }
        }
        // check loss
        if(deathScript.gameOver == true){
            Debug.Log("Game over!");
            over = true;
            invisibleWall.SetActive(false);
            // send pacman out of game
            if(pacman.transform.position.y < 1800){
                mod3 += Time.deltaTime;
                y3 = y3 + mod3;
                Vector3 position = pacman.transform.position;
                position.y = y3;
                pacman.transform.position = position;
            } else {
                pacman.SetActive(false);
            }
            // trigger text if pacman is enough up above
            if(pacman.transform.position.y > 50f){
                gameOverText.SetActive(true);
                if(bellLock == false){
                    AudioManager.instance.playSFX(AudioManager.instance.gameOverBell, null);
                    bellLock = true;
                } 
            }
            // add physics to powerups
            foreach(Transform child in powerUps.GetComponentsInChildren<Transform>()){
                Collider col = child.GetComponent<Collider>();
                if(col != null){
                    col.isTrigger = false;
                }
            }
            if(powerUps.GetComponent<Rigidbody>() == null){
                powerUps.gameObject.AddComponent<Rigidbody>();
            }
            // add physics to points
            foreach(Transform child in points.GetComponentsInChildren<Transform>()){
                Collider col = child.GetComponent<Collider>();
                if(col != null){
                    col.isTrigger = false;
                }
                if(child.GetComponent<Rigidbody>() == null){
                    child.gameObject.AddComponent<Rigidbody>();
                }
            }
        }
    }
}
