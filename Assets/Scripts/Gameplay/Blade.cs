using UnityEngine;

public class Blade : MonoBehaviour
{
    private Camera mainCamera;
    private TrailRenderer trail;

    void Awake()
    {
        mainCamera = Camera.main;
        trail = GetComponent<TrailRenderer>();
        trail.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            trail.enabled = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            trail.enabled = false;
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mouse = Input.mousePosition;
            mouse.z = 10f;

            Vector3 world = mainCamera.ScreenToWorldPoint(mouse);

            transform.position = world;
        }
    }
}