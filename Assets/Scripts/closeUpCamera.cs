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
        target = pacmanCenter.transform.TransformPoint(pacmanCenter.center);
        transform.position = target + offset;
    }
}
