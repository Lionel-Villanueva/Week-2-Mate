using UnityEngine;

public class DistanceBetweenObjects : MonoBehaviour
{
    public GameObject objectA;
    public GameObject objectB;


    void Start()
    {
        float distance = Vector3.Distance(objectA.transform.position, objectB.transform.position);
        print("Distance between Object A and Object B: " + distance);
    }
}
