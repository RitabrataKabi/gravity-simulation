using UnityEngine;

public class sim_manager : MonoBehaviour
{
    internal Rigidbody[] rigidbodies;

    static float G = 0.0667f; //gravitational constant value changed due to simulation size

    public float multiplier;

    void Start()
    {
        rigidbodies = new Rigidbody[transform.childCount];

        for (int i = 0; i <= transform.childCount - 1; i++)
        {
            Transform t = transform.GetChild(i);

            if (t.GetComponent<Rigidbody>())
            {
                rigidbodies[i] = t.GetComponent<Rigidbody>();
            }
            else
            {
                rigidbodies[i] = t.gameObject.AddComponent<Rigidbody>();
            }
        }

    }

    void FixedUpdate()
    {
        for (int i = 0; i <= rigidbodies.Length - 1; i++)
        {
            Rigidbody rb = rigidbodies[i];
            Vector3 forceVector = Vector3.zero;

            for (int j = 0; j <= rigidbodies.Length - 1; j++)
            {
                if (j == i) { continue; }

                //calculate distance with the observation body with other bodies in the system
                //calculate their forces
                //add the force vector to in the temp forceVector to later add the vector to the rigidbody's force

                Rigidbody rb2 = rigidbodies[j];

                float squaredDist = Vector3.SqrMagnitude(rb.transform.position - rb2.transform.position);
                Vector3 directionVector = -rb.transform.position + rb2.transform.position; /*this part is wrong, need to divide by magnitude for actual unit vector direction*/
                Vector3 calculatedForce = (G * rb.mass * rb2.mass / squaredDist) * directionVector;

                forceVector += calculatedForce;
            }

            rb.AddForce(forceVector * multiplier);
        }
    }
}
