using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topLowerBound = 30.0f;
    private float leftRightBound = 30.0f;

    void Update()
    {
        
        if (transform.position.z > topLowerBound || transform.position.z < -topLowerBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.x > leftRightBound || transform.position.x < -leftRightBound)
        {
            Destroy(gameObject);
        }
        
    }
}
