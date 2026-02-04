using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{

    public GameObject pipePrefab;
    public float spawnRate = 2;
    private float timer = 0;
    public float verticalOffset = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Pipe Spawner Started");
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        spawnPipe();

    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - verticalOffset;
        float highestPoint = transform.position.y + verticalOffset;
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            Instantiate(pipePrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
            timer = 0;

        }
    }
}
