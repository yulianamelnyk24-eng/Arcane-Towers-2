
using UnityEngine;

public class ArcherProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float hitDistance = 0.2f;

    private Transform target;
    private int damage;

    private LineRenderer arrowBody;
    private LineRenderer arrowHead;
    private LineRenderer arrowTrail;

    public static void Launch(Transform start, Transform target, int damage)
    {
        if (start == null || target == null)
            return;

        GameObject obj = new GameObject("Archer Arrow");

        obj.transform.position = start.position + Vector3.up * 0.35f;

        ArcherProjectile projectile =
            obj.AddComponent<ArcherProjectile>();

        projectile.target = target;
        projectile.damage = damage;

        projectile.CreateVisual();

        Debug.Log("Лучник випустив стрілу!");
    }

    private void CreateVisual()
    {
        Material material =
            new Material(Shader.Find("Sprites/Default"));

        arrowBody = CreateLine(
            "Arrow Body", 0.055f, 1000,
            new Color(1f, 0.75f, 0.15f),
            new Color(1f, 0.95f, 0.5f),
            material
        );

        arrowHead = CreateLine(
            "Arrow Head", 0.07f, 1001,
            Color.cyan, Color.cyan,
            material
        );

        arrowTrail = CreateLine(
            "Arrow Trail", 0.06f, 999,
            new Color(0.1f, 0.8f, 1f, 0.8f),
            new Color(0.1f, 0.8f, 1f, 0f),
            material
        );

        arrowBody.positionCount = 2;
        arrowHead.positionCount = 3;
        arrowTrail.positionCount = 2;
    }

    private LineRenderer CreateLine(
        string objectName,
        float width,
        int sortingOrder,
        Color startColor,
        Color endColor,
        Material material)
    {
        GameObject lineObject = new GameObject(objectName);
        lineObject.transform.SetParent(transform);

        LineRenderer line =
            lineObject.AddComponent<LineRenderer>();

        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = width;
        line.endWidth = width;
        line.material = material;
        line.startColor = startColor;
        line.endColor = endColor;
        line.sortingOrder = sortingOrder;
        line.numCapVertices = 4;
        line.numCornerVertices = 4;

        return line;
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = target.position - transform.position;
        direction.z = 0f;

        float distance = direction.magnitude;

        if (distance <= hitDistance)
        {
            HitTarget();
            return;
        }

        direction.Normalize();

        transform.position +=
            direction * speed * Time.deltaTime;

        UpdateVisual(direction);
    }

    private void UpdateVisual(Vector3 direction)
    {
        Vector3 position = transform.position;

        Vector3 tip = position + direction * 0.18f;
        Vector3 tail = position - direction * 0.18f;

        Vector3 side = new Vector3(
            -direction.y,
            direction.x,
            0f
        );

        arrowBody.SetPosition(0, tail);
        arrowBody.SetPosition(1, tip);

        arrowHead.SetPosition(
            0, tip - direction * 0.12f + side * 0.09f
        );

        arrowHead.SetPosition(1, tip);

        arrowHead.SetPosition(
            2, tip - direction * 0.12f - side * 0.09f
        );

        arrowTrail.SetPosition(
            0, tail - direction * 0.02f
        );

        arrowTrail.SetPosition(
            1, tail - direction * 0.35f
        );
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
        else
        {
            UnitHealth unit =
                target.GetComponent<UnitHealth>();

            if (unit != null)
                unit.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
