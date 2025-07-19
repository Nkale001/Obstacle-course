using UnityEngine;

public class Scorer : MonoBehaviour
{
    int collisionCount = 0;
    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("Oooops you have bumped into an obstacle, current hit count : " + ++collisionCount);
    }
}
