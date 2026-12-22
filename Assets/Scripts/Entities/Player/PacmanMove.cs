using UnityEngine;
using UnityEngine.InputSystem;

public class PacmanMove : MonoBehaviour
{   
    public Rigidbody rb;
    public float speed = 100f;
    public float groundedSpeed = 500f;
    public float maxSpeed = 100f;
    public float groundedMaxSpeed = 500f;
    public Transform model;
    public float bumpStrength;
    public float gravityStrength;
    static public Vector3 centerAxis;
    static public Rigidbody pacmanRb;
    public float pushForce = 80.0f;
    Vector3 directionR;
    Vector3 direction;
    float inputHr;
    float inputVr;
    float inputH;
    float inputV;
    private InputAction Move;
    public deathBehaviour deathScript;
    // raycast for groundcheck
    public LayerMask groundLayer;
    public LayerMask grippyLayer;
    public float groundCheckDistance = 7.0f; // tune to Pacman's collider size
    public float groundCheckRadius = 20f;
    bool grounded()
    {
 	    if(Physics.OverlapSphere(centerAxis, groundCheckRadius, groundLayer).Length > 0)         // Physics.OverlapSphere returns an Array of information on the object it hit, if there's something it the array (if > 0) then it hit something! :D
        {
           return true; 
        } 
        else if (Physics.OverlapSphere(centerAxis, groundCheckRadius, grippyLayer).Length > 0)
        {
            return true;    
        } 
        else
        {
            return false;
        }
    }
    bool gripping()
    {
        return Physics.OverlapSphere(centerAxis, groundCheckRadius, grippyLayer).Length > 0;
    }
    public bool instantStop = true;
    /*
    RaycastHit gHit;
    bool willHitGround(){return Physics.SphereCast(centerAxis, groundCheckRadius, Vector3.down, out gHit, groundCheckDistance, groundLayer);}
    */

    // input leak prevention
    void OnEnable()
    {
	    InputSystem.actions.FindActionMap("Player").Enable();
    }
    void OnDisable()
    {
	    InputSystem.actions.FindActionMap("Player").Disable();
    }

    void Awake()
    {
        Move = InputSystem.actions.FindAction("Move");
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
	    pacmanRb = rb;
    }

    void Update(){
        // get player input loose
        inputH = Input.GetAxis("Horizontal");
        inputV = Input.GetAxis("Vertical");
        // get player input tight
        inputHr = Input.GetAxisRaw("Horizontal");
        inputVr = Input.GetAxisRaw("Vertical");

        // gamepad override if active
        if(Gamepad.current != null)
        {
            Vector2 stick = Move.ReadValue<Vector2>(); // CLAUDE: add
            if(stick.magnitude > 0.3f){ // CLAUDE: add — gamepad overrides keyboard when active
                inputH = stick.x;
                inputV = stick.y;
                inputHr = stick.x;
                inputVr = stick.y;
            }
        }

        if(gameController.closeUp == true){
            if(gameController.ccDir == 1){
                inputH = Input.GetAxis("Vertical");
                inputV = -Input.GetAxis("Horizontal");
                inputHr = Input.GetAxisRaw("Vertical");
                inputVr = -Input.GetAxisRaw("Horizontal");
            } else if(gameController.ccDir == 2){
                  // get player input loose
                inputH = -Input.GetAxis("Horizontal");
                inputV = -Input.GetAxis("Vertical");
                // get player input tight
                inputHr = -Input.GetAxisRaw("Horizontal");
                inputVr = -Input.GetAxisRaw("Vertical");
            } else if(gameController.ccDir == 3){
                inputH = -Input.GetAxis("Vertical");
                inputV = Input.GetAxis("Horizontal");
                inputHr = -Input.GetAxisRaw("Vertical");
                inputVr = Input.GetAxisRaw("Horizontal");
            }
        }

	    directionR = new Vector3(inputHr, 0, inputVr).normalized; // Get p. raw inpt
        direction = new Vector3(inputH, 0, inputV); // Get player input
        centerAxis = GetComponent<BoxCollider>().transform.TransformPoint(GetComponent<BoxCollider>().center);
	    Debug.DrawLine(centerAxis, centerAxis + rb.linearVelocity, Color.pink, 0.1f, false);
    }

    void FixedUpdate()
    {

        // Gravity
        if(deathBehaviour.respawning == false && !gripping()){
            if(rb.linearVelocity.y > 0.4f && !grounded()){ // going up
                //Debug.Log("going up!");
                rb.AddForce(Vector3.down * gravityStrength * 0.8f, ForceMode.Acceleration);
            } else if(!grounded()){ // going down
                //Debug.Log("going down");
                rb.AddForce(Vector3.down * gravityStrength * 2f, ForceMode.Acceleration);
            } else {
                rb.AddForce(Vector3.down * gravityStrength * 1f, ForceMode.Acceleration);
            }
        } else {
            rb.AddForce(Vector3.down * gravityStrength * 0.1f, ForceMode.Force);
        }

        // Movement
        if(grounded()){ // make it tight
            if(directionR.sqrMagnitude > 0.1f){ // player is pressing keys
                // define damping level
                if(BoardRotate.rotatingBoard && !gripping()){
                    rb.linearDamping = 2f;
                } 
                else if (gripping())
                {
                    rb.linearDamping = 7f;
                }
                else 
                {
                    rb.linearDamping = 6f;
                }
                // Make pacman move
                if(Mathf.Abs(inputHr) >= Mathf.Abs(inputVr)) // is pressing Horizontal keys 
                {
                    rb.AddForce(directionR * groundedSpeed, ForceMode.Force);
                    //rb.AddForce(new Vector3(inputHr * gSpeed * Time.deltaTime, 0, 0), ForceMode.VelocityChange);
                }
                if(Mathf.Abs(inputVr) >= Mathf.Abs(inputHr))
                {
                    rb.AddForce(directionR * groundedSpeed, ForceMode.Force);
                    //rb.AddForce(new Vector3(0, 0, inputVr * gSpeed * Time.deltaTime), ForceMode.VelocityChange);

                }
            } else if(instantStop && !BoardRotate.rotatingBoard){ // stop player movement completly
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                rb.linearDamping = 5f;
            } else { // player stopped
                rb.linearDamping = 2f;
            }
        }else{ // let it loose
            rb.linearDamping = 1f; // reduce "atrito"
            rb.AddForce(direction * speed, ForceMode.Force); // Move pacman physics accurate
        }


        if(deathBehaviour.respawning == true && rb.transform.position.y < 20f){
            deathBehaviour.respawning = false;
            deathScript.active = true;
            Debug.Log("RESET RESPAWN");
        } else if(deathBehaviour.respawning == true && rb.transform.position.y > 1000f) {
		// block movement if pacman is off screen
 		Vector3 vel = Vector3.zero;
		vel.y = rb.linearVelocity.y;
		rb.linearVelocity = vel;
	}
	//Debug.Log("Y: " + transform.position.y + " | Grounded: " + grounded());
	//rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed); // clamp speed
    }

    // physics, add counter force when hitting wall
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Wall")){
            Vector3 bumpDirection = collision.contacts[0].normal;
            rb.AddForce(bumpDirection * bumpStrength, ForceMode.Force);
        } else
      	if(collision.gameObject.CompareTag("Ghost")){
            collision.gameObject.GetComponent<Rigidbody>().AddForce(direction * pushForce, ForceMode.Impulse);
            collision.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * pushForce/2.5f, ForceMode.Impulse);
      	}
    }
    // DEBUG
    void OnDrawGizmos() {
        Gizmos.color = Color.blue;
	    //Gizmos.DrawWireSphere(castOrigin, groundCheckRadius);
	    Gizmos.DrawWireSphere(centerAxis, groundCheckRadius);
        // draw wire sphere at origin, then another at origin + down*distance
    }
}
