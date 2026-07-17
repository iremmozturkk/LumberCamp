using System.Collections;
using UnityEngine;

public class PlayerAttackAnimation : MonoBehaviour
{
    public float attackTiltAngle = 15f;
    public float attackDuration = 0.1f;

    private Quaternion originalRotation;
    private bool isAnimating = false;

    void Start()
    {
        originalRotation = transform.rotation;
    }

    public void PlayAttackAnimation()
    {
        if (!isAnimating)
        {
            StartCoroutine(AttackAnimationRoutine());
        }
    }

    private IEnumerator AttackAnimationRoutine()
    {
        isAnimating = true;

        Quaternion attackRotation = originalRotation * Quaternion.Euler(attackTiltAngle, 0f, 0f);

        transform.rotation = attackRotation;

        yield return new WaitForSeconds(attackDuration);

        transform.rotation = originalRotation;

        isAnimating = false;
    }
}