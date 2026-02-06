using UnityEngine;

public class ForceTest : MonoBehaviour
{
    void Start()
    {
        GetComponent<Rigidbody>()
            .AddForce(Vector3.forward * 300);
    }
}
