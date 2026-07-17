using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Joystick joystick;

    [Header("Settings")]
    [SerializeField] private float moveThreshold = 0.1f;

    private void Update()
    {
        if (animator == null || joystick == null)
            return;

        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
        float speed = input.magnitude;

        if (speed < moveThreshold)
            speed = 0f;

        animator.SetFloat("Speed", speed);
    }

    public void PlayChopAnimation()
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator baðlý deðil!");
            return;
        }

        Debug.Log("CHOP ANIMATION TRIGGERED");
        animator.ResetTrigger("Chop");
        animator.SetTrigger("Chop");
    }
}