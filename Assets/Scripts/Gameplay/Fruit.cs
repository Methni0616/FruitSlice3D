using UnityEngine;

public class Fruit : MonoBehaviour
{
    private bool sliced = false;

    private void OnTriggerEnter(Collider other)
    {
        if (sliced) return;

        if (other.CompareTag("Blade"))
        {
            sliced = true;

            GameManager.Instance.AddScore(1);

            Destroy(gameObject);
        }
    }
}