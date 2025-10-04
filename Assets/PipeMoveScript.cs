using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{

    public float moveSpeed = 5;
    public float deadZone = -45;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime; // having Time.deltaTime ensures consistency regardless of PC specs

        if (transform.position.x < deadZone) // deletes the object when it hits a certain range in x
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }
    }
}
