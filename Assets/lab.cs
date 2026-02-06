using UnityEngine;

public class lab : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Collision with " + col.gameObject.name);
    }
    void OnTriggerEnter(Collider col)
    {
        Debug.Log("Trigger with " + col.gameObject.name);
    }
}