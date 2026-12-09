using UnityEngine;

public class planet_prefs : MonoBehaviour
{
    [SerializeField] private Vector3 initialSpeed;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = initialSpeed;
    }
}
