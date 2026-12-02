
using UnityEngine;

[RequireComponent(typeof(UnitCombat))]
public class UnitMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 0.7f;

    private UnitCombat combat;
    private Animator animator;

    private void Awake()
    {
        combat = GetComponent<UnitCombat>();

        // Автоматично шукаємо Animator
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (combat == null)
            return;

        // Якщо цілі немає — стоїмо
        if (combat.CurrentTarget == null)
        {
            SetAnimationSpeed(0f);
            return;
        }

        Transform target = combat.CurrentTarget;

        float distance = Vector2.Distance(
            transform.position,
            target.position
        );

        // Якщо ціль далеко — рухаємося
        if (distance > combat.attackRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );

            SetAnimationSpeed(1f);
        }
        else
        {
            // Якщо вже біля цілі — зупиняємося
            SetAnimationSpeed(0f);
        }
    }

    private void SetAnimationSpeed(float speed)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }
    }
}
