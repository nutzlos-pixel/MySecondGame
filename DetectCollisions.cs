using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    public GameObject foodObject;
    private static uint _scoreCount;
    private void OnTriggerEnter(Collider foodObject)
    {
        Destroy(gameObject);
        Destroy(foodObject);
        _scoreCount++;
        Debug.Log($"Score = {_scoreCount}");
    }

}
