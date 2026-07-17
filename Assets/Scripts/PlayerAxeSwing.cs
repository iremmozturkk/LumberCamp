using System.Collections;
using UnityEngine;

public class PlayerAxeSwing : MonoBehaviour
{
    public Transform axeHolder;

    public float swingAngle = 65f;
    public float swingDownTime = 0.12f;
    public float swingUpTime = 0.18f;

    private Quaternion originalRotation;
    private bool isSwinging = false;

    void Start()
    {
        if (axeHolder != null)
        {
            originalRotation = axeHolder.localRotation;
        }
    }

    public void PlaySwing()
    {
        if (axeHolder == null)
        {
            return;
        }

        if (!isSwinging)
        {
            StartCoroutine(SwingRoutine());
        }
    }

    private IEnumerator SwingRoutine()
    {
        isSwinging = true;

        Quaternion startRotation = originalRotation;
        Quaternion hitRotation = originalRotation * Quaternion.Euler(swingAngle, 0f, 0f);

        float timer = 0f;

        while (timer < swingDownTime)
        {
            timer += Time.deltaTime;
            float t = timer / swingDownTime;

            axeHolder.localRotation = Quaternion.Lerp(startRotation, hitRotation, t);

            yield return null;
        }

        timer = 0f;

        while (timer < swingUpTime)
        {
            timer += Time.deltaTime;
            float t = timer / swingUpTime;

            axeHolder.localRotation = Quaternion.Lerp(hitRotation, startRotation, t);

            yield return null;
        }

        axeHolder.localRotation = originalRotation;

        isSwinging = false;
    }
}