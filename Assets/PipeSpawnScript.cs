using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 5;
    private float timer = 0;
    public float heightOffset = 6;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe(); // spawns one immediately
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime; // adds to the timer consistently
        } else
        {
            spawnPipe();
            timer = 0; // resets timer
        }
    }

    void spawnPipe() // function that makes a pipe
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;  

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation); // spawns pipe depending on spawnRate
        // uses "new Vector3" to customize our our vector3d positioning
        // Random.Range chooses a number between two values: lowestPoint and highestPoint
        // 0 for z and transform.position.x to stay the same
    }
}
