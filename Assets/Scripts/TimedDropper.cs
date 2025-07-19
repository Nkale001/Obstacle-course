using UnityEngine;

public class TimedDropper : MonoBehaviour
{

    [SerializeField]float timeToWait = 2f;
    MeshRenderer myMeshRenderer;
    Rigidbody myRigidBody;

    void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myMeshRenderer.enabled = false;

        myRigidBody = GetComponent<Rigidbody>();
        myRigidBody.useGravity = false;
    }
    void Update()
    {
        if (Time.time > timeToWait && GetComponent<Transform>().position.y > 0f)
        {
            myMeshRenderer.enabled = true;
            Debug.Log("Watch Out for Sky Drop Obstacles!!!!!");
            myRigidBody.useGravity = true;
        }
        else
        {
            GetComponent<Rigidbody>().useGravity = false;
        }

    }
}
