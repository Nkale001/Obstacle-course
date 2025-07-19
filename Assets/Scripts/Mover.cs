using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PrintInstructions();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    void PrintInstructions()
    {
        Debug.Log("Welcome to Obstacle Course!!");
        Debug.Log("Move using arrow keys.");
        Debug.Log("Win by not bumping into any obstacles or the outer boundaries.");
        Debug.Log("Good Luck !!");
    }

    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;
        float yValue = 0f;
        float zValue = Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;
        transform.Translate(xValue, yValue, zValue);
    }
}
