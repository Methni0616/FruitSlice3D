using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject[] fruits;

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

        GameObject fruit = Instantiate(
            fruits[randomIndex],
            spawnPos,
            Quaternion.identity
        );
        fruit.transform.localScale = Vector3.one * 8f;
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