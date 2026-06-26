using UnityEngine;

public class Fruit : MonoBehaviour
{
    public GameObject juiceEffect;

    private bool sliced = false;

    private void OnTriggerEnter(Collider other)
    {
        if (sliced) return;

        if (other.CompareTag("Blade"))
        {
            sliced = true;

            GameManager.Instance.AddScore(1);

            if (juiceEffect != null)
            {
                GameObject effect = Instantiate(
                    juiceEffect,
                    transform.position,
                    Quaternion.identity
                );

                effect.GetComponent<ParticleSystem>().Play();

                Destroy(effect, 2f);
            }

            Destroy(gameObject);
        }
    }
}