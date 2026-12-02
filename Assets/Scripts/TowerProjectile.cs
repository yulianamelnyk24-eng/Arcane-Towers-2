
using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    private Transform target;
    private int damage;
    private float speed = 12f;

    private static Sprite bulletSprite;

    public static void Launch(
        Transform startPoint,
        Transform target,
        int damage,
        float speed = 12f
    )
    {
        if (startPoint == null || target == null)
            return;

        GameObject bullet = new GameObject("Tower Bullet");

        bullet.transform.position = startPoint.position;

        TowerProjectile projectile =
            bullet.AddComponent<TowerProjectile>();

        projectile.target = target;
        projectile.damage = damage;
        projectile.speed = speed;

        SpriteRenderer renderer =
            bullet.AddComponent<SpriteRenderer>();

        renderer.sprite = GetBulletSprite();
        renderer.color = new Color(1f, 0.75f, 0.15f, 1f);
        renderer.sortingOrder = 100;

        TrailRenderer trail =
            bullet.AddComponent<TrailRenderer>();

        trail.time = 0.18f;
        trail.startWidth = 0.16f;
        trail.endWidth = 0.01f;
        trail.material = new Material(
            Shader.Find("Sprites/Default")
        );

        trail.startColor = new Color(1f, 0.8f, 0.2f, 1f);
        trail.endColor = new Color(1f, 0.3f, 0f, 0f);
    }

    private void Update()
    {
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

        if (Vector2.Distance(
            transform.position,
            target.position
        ) < 0.15f)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        if (target != null)
        {
            UnitHealth health =
                target.GetComponent<UnitHealth>();

            if (health == null)
                health = target.GetComponentInParent<UnitHealth>();

            if (health == null)
                health = target.GetComponentInChildren<UnitHealth>();

            if (health != null)
                health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    private static Sprite GetBulletSprite()
    {
        if (bulletSprite != null)
            return bulletSprite;

        int size = 32;
        Texture2D texture = new Texture2D(size, size);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - size / 2f;
                float dy = y - size / 2f;

                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                texture.SetPixel(
                    x,
                    y,
                    distance < 13f
                        ? Color.white
                        : Color.clear
                );
            }
        }

        texture.Apply();

        bulletSprite = Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100
        );

        return bulletSprite;
    }
}
