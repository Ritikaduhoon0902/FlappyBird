using UnityEngine;

public class obstaclespawner : MonoBehaviour
{
   [SerializeField] private GameObject obstacleprefab;
   [SerializeField] private float spawninterval = 2f;
   [SerializeField] private float minY = -2f;
   [SerializeField] private float maxY = 2f;

     private void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), 0f, spawninterval);
    }

    // Update is called once per frame
    private void SpawnObstacle()
    {
        Vector3 spawnPosition = new Vector3(transform.position.x, Random.Range(minY, maxY), transform.position.z);
        Instantiate(obstacleprefab, spawnPosition , transform.rotation, transform);
    }
}
