using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        VectorM3 vectorTest = new VectorM3(4,5,5);
        VectorM3 vectorTest2 = new VectorM3(2,4,5);

        Debug.Log(vectorTest.Magnitude());
        Debug.Log(vectorTest.Normalize().Magnitude());
        Debug.Log(VectorM3.Dot(vectorTest, vectorTest2));
        Debug.Log(VectorM3.Angle(vectorTest, vectorTest2));
    }

    void Update()
    {
        
    }
}
