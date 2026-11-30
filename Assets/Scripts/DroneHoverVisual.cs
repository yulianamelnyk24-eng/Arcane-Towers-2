
using UnityEngine;

public class DroneHoverVisual : MonoBehaviour
{
    [Header("Hover Settings")]
    public float hoverHeight = 0.08f;
    public float hoverSpeed = 2.5f;
    public float tiltAngle = 3f;

    private Transform visual;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();

        visual = sprite != null ? sprite.transform : transform;

        startPosition = visual.localPosition;
        startRotation = visual.localRotation;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * hoverSpeed);

        // Піднімаємо спрайт, якщо він є дочірнім об'єктом
        if (visual != transform)
        {
            Vector3 position = startPosition;
            position.y += wave * hoverHeight;
            visual.localPosition = position;
        }

        // Легке похитування
        visual.localRotation = startRotation *
            Quaternion.Euler(0f, 0f, wave * tiltAngle);
    }

    private void OnDisable()
    {
        if (visual == null)
            return;

        visual.localPosition = startPosition;
        visual.localRotation = startRotation;
    }
}
