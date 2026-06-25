using UnityEngine;

public class Blade : MonoBehaviour
{
    private Camera mainCamera;
    private TrailRenderer trail;
    private Collider bladeCollider;

    void Awake()
    {
        mainCamera = Camera.main;
        trail = GetComponent<TrailRenderer>();
        bladeCollider = GetComponent<Collider>();

        trail.enabled = false;
        bladeCollider.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            trail.enabled = true;
            bladeCollider.enabled = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            trail.enabled = false;
            bladeCollider.enabled = false;
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mouse = Input.mousePosition;
            mouse.z = Mathf.Abs(mainCamera.transform.position.z);

            transform.position = mainCamera.ScreenToWorldPoint(mouse);
        }
    }
}