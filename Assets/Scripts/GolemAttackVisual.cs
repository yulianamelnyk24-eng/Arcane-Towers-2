
using System.Collections;
using UnityEngine;

public class GolemAttackVisual : MonoBehaviour
{
    [Header("Punch Settings")]
    public float attackDuration = 0.4f;
    public float punchScale = 1.12f;
    public float punchAngle = 12f;

    [Header("Glow")]
    public Color attackColor = new Color(0.3f, 0.8f, 1f);

    private Transform visual;
    private SpriteRenderer spriteRenderer;

    private Vector3 originalScale;
    private Quaternion originalRotation;
    private Color originalColor;

    private Coroutine attackCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            visual = spriteRenderer.transform;
        else
            visual = transform;

        originalScale = visual.localScale;
        originalRotation = visual.localRotation;

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void PlayPunch()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            ResetVisual();
        }

        attackCoroutine = StartCoroutine(PunchAnimation());
    }

    private IEnumerator PunchAnimation()
    {
        float halfDuration = attackDuration / 2f;
        float timer = 0f;

        Quaternion punchRotation =
            originalRotation *
            Quaternion.Euler(0f, 0f, -punchAngle);

        // Різкий замах
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / halfDuration);

            visual.localScale = Vector3.Lerp(
                originalScale,
                originalScale * punchScale,
                t
            );

            visual.localRotation = Quaternion.Slerp(
                originalRotation,
                punchRotation,
                t
            );

            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(
                    originalColor,
                    attackColor,
                    t
                );
            }

            yield return null;
        }

        // Повернення
        timer = 0f;

        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / halfDuration);

            visual.localScale = Vector3.Lerp(
                originalScale * punchScale,
                originalScale,
                t
            );

            visual.localRotation = Quaternion.Slerp(
                punchRotation,
                originalRotation,
                t
            );

            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(
                    attackColor,
                    originalColor,
                    t
                );
            }

            yield return null;
        }

        ResetVisual();
        attackCoroutine = null;
    }

    private void ResetVisual()
    {
        visual.localScale = originalScale;
        visual.localRotation = originalRotation;

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }

    private void OnDisable()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        if (visual != null)
            ResetVisual();
    }
}
