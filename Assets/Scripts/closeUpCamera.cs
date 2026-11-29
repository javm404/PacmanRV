using UnityEngine;

public class closeUpCamera : MonoBehaviour
{
    public BoxCollider pacmanCenter;
    public Vector3 target;
    public Vector3 offset;

    void Start()
    {
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
        offset = transform.position - target;
    }

    void LateUpdate()
    {
        if(Input.GetKeyDown(KeyCode.Q)){
            offset = Quaternion.Euler(0, -90f, 0) * offset;
        } else if(Input.GetKeyDown(KeyCode.E)){
            offset = Quaternion.Euler(0, 90f, 0) * offset;
        }
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
        transform.position = target + offset;
    }
}
