using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class BoardRotate : MonoBehaviour
{
    public Rigidbody rb;
    float xAngle = 0f;
    float zAngle = 0f;
    public float rotateAmnt = 5f;
    public float maxAngle = 30f;
    public float rollBack = 1.6f;
    public static bool rotatingBoard = false;
    // gamepad
    private InputAction RotateBoard;
    private Vector2 stickInpt;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }
    // avoid input leakage
    void OnEnable()
    {
	    InputSystem.actions.FindActionMap("Player").Enable();
    }
    void OnDisable()
    {
	    InputSystem.actions.FindActionMap("Player").Disable();
    }
    // gamepad input too
    void Awake()
    {
    	RotateBoard = InputSystem.actions.FindAction("RotateBoard");
	stickInpt = RotateBoard.ReadValue<Vector2>();
    }
    // keyboard input
    void FixedUpdate()
    {
	stickInpt = RotateBoard.ReadValue<Vector2>();
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || stickInpt != Vector2.zero){
            rotatingBoard = true;
	    
            float moveX = 0f;
            float moveZ = 0f;

            // keyboard
            if (Input.GetKey(KeyCode.W)) moveX += rotateAmnt;
            if (Input.GetKey(KeyCode.S)) moveX -= rotateAmnt;
            if (Input.GetKey(KeyCode.D)) moveZ -= rotateAmnt;
            if (Input.GetKey(KeyCode.A)) moveZ += rotateAmnt;

            // gamepad
            if(stickInpt != Vector2.zero){
                moveZ -= rotateAmnt*stickInpt.x;
                moveX += rotateAmnt*stickInpt.y;
            }

            // change rotation is closeUp came is active
            if(gameController.closeUp == true){
                if(gameController.ccDir == 1){
                    float tempX = moveX;
                    moveX = moveZ;
                    moveZ = -tempX;
                } else if(gameController.ccDir == 2){
                    moveX = -moveX;
                    moveZ = -moveZ;
                } else if(gameController.ccDir == 3){
                    float tempX = moveX;
                    moveX = -moveZ;
                    moveZ = tempX;
                }
            }

            xAngle += moveX;
            zAngle += moveZ;

            // apply clamp
            xAngle = Mathf.Clamp(xAngle, -maxAngle, maxAngle);
            zAngle = Mathf.Clamp(zAngle, -maxAngle, maxAngle);
	    
            // apply rotation
            Quaternion trgtRotation = Quaternion.Euler(xAngle,0,zAngle);
            rb.MoveRotation(trgtRotation);
        } else {
            if(zAngle != 0){
                zAngle = Mathf.MoveTowards(zAngle, 0, rollBack);
            }
            if(xAngle != 0){
                xAngle = Mathf.MoveTowards(xAngle, 0, rollBack);
            }

            // apply rotation
	    Quaternion trgtRotation = Quaternion.Euler(xAngle,0,zAngle);
            rb.MoveRotation(trgtRotation);
        }
        if(transform.eulerAngles == Vector3.zero){
            rotatingBoard = false;
        }
    }
}
