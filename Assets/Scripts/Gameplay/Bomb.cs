using UnityEngine;

public class Bomb : MonoBehaviour
{
    private bool exploded = false;

    private void OnTriggerEnter(Collider other)
    {
        if (exploded) return;

        if (other.CompareTag("Blade"))
        {
            exploded = true;

            Debug.Log("GAME OVER");

            Destroy(gameObject);
        }
    }
}