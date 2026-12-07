using UnityEngine;

public class GhostBase : MonoBehaviour
{
    public bool tagged = false;
    public enum ghostState { deciding, moving, attacking, tackling }
    public ghostState state;
    public bool pinged;

    // call void Functions() like this: 
    // public virtual void Function()
    // ^^^^^^-- this way the function can be overriten cleanly by the individual scripts
}