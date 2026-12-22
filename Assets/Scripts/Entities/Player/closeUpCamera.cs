using UnityEngine;
using UnityEngine.InputSystem;

public class closeUpCamera : MonoBehaviour
{
    public BoxCollider pacmanCenter;
    public Vector3 target;
    public Vector3 offset;
    public InputAction ccRotateLeft;
    public InputAction ccRotateRight;

    void Start()
    {
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
        offset = transform.position - target;
    }

    public void Awake()
    {
        ccRotateLeft = InputSystem.actions.FindAction("ccRotateLeft");
 	    ccRotateRight = InputSystem.actions.FindAction("ccRotateRight");
    }
    void LateUpdate()
    {
        if(Input.GetKeyDown(KeyCode.Q) || ccRotateLeft.WasPerformedThisFrame()){
	        Debug.Log("Rotate Left");
            offset = Quaternion.Euler(0, -90f, 0) * offset;
        } else if(Input.GetKeyDown(KeyCode.E) || ccRotateRight.WasPerformedThisFrame()){
	        Debug.Log("Rotate Right");
            offset = Quaternion.Euler(0, 90f, 0) * offset;
        }
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
        transform.position = target + offset;
    }
}
