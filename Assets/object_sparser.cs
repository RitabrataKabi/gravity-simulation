using UnityEngine;

public class object_sparser : MonoBehaviour
{
    //the idea is to place all the objects under the parent under a fibonacci series in 2d a plane and see them interact with each other

    //to calculate the fibonacci sequence going to use the F = Fn - 1 + Fn - 2; starting with the first two values

    void Start()
    {
        int childCount = transform.childCount;

        Vector3[] positionList = new Vector3[childCount];

        float secondLastTerm = 0, lastTerm = 1;

        //calculate the sequence
        for (int i = 0; i <= childCount - 1; i++)
        {
            float newTerm = secondLastTerm + lastTerm;

            secondLastTerm = lastTerm;
            lastTerm = newTerm;

            positionList[i] = new Vector3(newTerm, newTerm, 0);

            transform.GetChild(i).position = new Vector3(newTerm, 0, 0);
        }

#if UNITY_EDITOR
        Debug.Log(positionList);
#endif
    }
}
