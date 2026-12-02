
using System.Collections;
using UnityEngine;

public class UnitAttackVisual : MonoBehaviour
{
    [Header("Attack Animation")]
    public float attackDuration = 0.22f;
    public float tiltAngle = 18f;
    public float punchScale = 1.12f;

    private Vector3 originalScale;
    private Quaternion originalRotation;
    private Coroutine attackCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
    }

    public void PlayAttack()
    {
        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);

        attackCoroutine = StartCoroutine(AttackAnimation());
    }

    private IEnumerator AttackAnimation()
    {
        float halfDuration = attackDuration / 2f;
        float timer = 0f;

        // Фаза удару
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / halfDuration);

            transform.localScale = Vector3.Lerp(
                originalScale,
                originalScale * punchScale,
                t
            );

            transform.localRotation = Quaternion.Slerp(
                originalRotation,
                originalRotation * Quaternion.Euler(0, 0, -tiltAngle),
                t
            );

            yield return null;
        }

        // Повернення у звичайний стан
        timer = 0f;

        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / halfDuration);

            transform.localScale = Vector3.Lerp(
                originalScale * punchScale,
                originalScale,
                t
            );

            transform.localRotation = Quaternion.Slerp(
                originalRotation * Quaternion.Euler(0, 0, -tiltAngle),
                originalRotation,
                t
            );

            yield return null;
        }

        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        attackCoroutine = null;
    }
}
