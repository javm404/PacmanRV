using UnityEngine;

public class TreeBlossoms : MonoBehaviour
{
    public GameObject powerUp;
    private Vector3 position;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        position = transform.position;
        //Spawn(); Spawn();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Spawn()
    {
        GameObject spawned = Instantiate(powerUp, position, Quaternion.Euler(0, 0, 0));
        SphereCollider col = spawned.GetComponent<SphereCollider>();
        col.isTrigger = false;
    }
}
