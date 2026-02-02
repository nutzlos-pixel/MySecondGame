using UnityEngine;

public class FoodMoveForward : MonoBehaviour
{
    public float foodSpeed;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * foodSpeed);
    }
}
