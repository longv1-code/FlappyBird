using UnityEngine;

public class BIrdScript : MonoBehaviour
{  
    // putting these codes gives an area on the object in Unity to reference, whether from a component or simply changing its value
    public Rigidbody2D myRigidbody; // creates a reference to the Rigidbody2D component
    public float flapStrength; // creates a reference to the velocity to change via Unity
    public LogicScript logic;
    public bool birdIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // looks for the FIRST GameObject in the hierarchy with the tag "Logic"
        // and then gets the logic script component
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) // detects when the bird collides with an object
    {
        logic.gameOver();
        birdIsAlive = false;
        Debug.Log("Collided");
    }
}
