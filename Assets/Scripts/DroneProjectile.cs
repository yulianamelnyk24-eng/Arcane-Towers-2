
using UnityEngine;

public class DroneProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 5f;
    public float hitDistance = 0.15f;
    public int damage = 100;

    private Transform target;
    private bool initialized;

    public static void Launch(
        Transform shooter,
        Transform target,
        int damage)
    {
        if (shooter == null || target == null)
            return;

        GameObject projectileObject =
            new GameObject("Drone_EnergyProjectile");

        projectileObject.transform.position =
            shooter.position + Vector3.up * 0.15f;

        DroneProjectile projectile =
            projectileObject.AddComponent<DroneProjectile>();

        projectile.Initialize(target, damage);
    }

    private void Awake()
    {
        CreateProjectileVisual();
    }

    private void Initialize(Transform newTarget, int newDamage)
    {
        target = newTarget;
        damage = newDamage;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position)
            <= hitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        BuildingHealth building =
            target.GetComponent<BuildingHealth>();

        if (building != null)
        {
            building.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    private void CreateProjectileVisual()
    {
        int size = 32;

        Texture2D texture = new Texture2D(size, size);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - 15.5f;
                float dy = y - 15.5f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                Color pixel = Color.clear;

                if (distance < 14f)
                {
                    if (distance < 5f)
                        pixel = Color.white;
                    else if (distance < 9f)
                        pixel = new Color(0.2f, 0.9f, 1f, 1f);
                    else
                        pixel = new Color(0.05f, 0.35f, 1f, 0.8f);
                }

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        Sprite projectileSprite = Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            32
        );

        SpriteRenderer renderer =
            gameObject.AddComponent<SpriteRenderer>();

        renderer.sprite = projectileSprite;
        renderer.sortingOrder = 20;
    }
}
