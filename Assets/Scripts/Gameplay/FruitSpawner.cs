using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject[] fruits;
    public GameObject bombPrefab;

    public float minForce = 12f;
    public float maxForce = 18f;

    public float spawnInterval = 1.2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnFruit), 1f, spawnInterval);
    }

    void SpawnFruit()
    {
        if (fruits.Length == 0)
            return;

        int randomIndex = Random.Range(0, fruits.Length);

        float randomX = Random.Range(-2.5f, 2.5f);

        Vector3 spawnPos = new Vector3(randomX, -2f, 0);

        bool spawnBomb = Random.value < 0.2f;

        GameObject prefab = spawnBomb
            ? bombPrefab
            : fruits[randomIndex];

        GameObject fruit = Instantiate(
            prefab,
            spawnPos,
            Quaternion.identity
        );

        if (prefab == bombPrefab)
        {
            fruit.transform.localScale = Vector3.one * 2f;   // Adjust as needed
        }
        else
        {
            fruit.transform.localScale = Vector3.one * 8f;
        }

        Rigidbody rb = fruit.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 force = new Vector3(
                Random.Range(-2f, 2f),
                Random.Range(minForce, maxForce),
                Random.Range(0f, 2f)
            );

            rb.linearVelocity = force;

            rb.AddTorque(
                Random.insideUnitSphere * 15f,
                ForceMode.Impulse
            );
        }

        Destroy(fruit, 5f);
    }
}