using Unity.VisualScripting;
using UnityEngine;

public class TestThrustHandler : MonoBehaviour
{
    static double isInitialized;

    static Rigidbody rb;

    public static void Init(Rigidbody rigidbody)
    {
        rb = rigidbody;
    }

    public static void ApplyThrust(float thrust)
    {
        if(Input.GetKey(KeyCode.Space))
        {
            rb.AddForce((float)thrust * rb.transform.up);
        }
    }
}
