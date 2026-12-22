using UnityEngine;

public class safeSpace : MonoBehaviour
{
    public static bool isSafe = false;

    void Awake()
    {
        isSafe = false;
    }

    void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("SafePlace"))
        {
            isSafe = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SafePlace"))
        {
            isSafe = false;
        }
    }
}
