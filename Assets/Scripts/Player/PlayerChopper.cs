using System.Collections;
using UnityEngine;

public class PlayerChopper : MonoBehaviour
{
    [Header("Chop Settings")]
    [SerializeField] private int axeDamage = 1;

    [Tooltip("Ýki vuruþ arasýndaki toplam süre.")]
    [SerializeField] private float chopInterval = 0.9f;

    [Tooltip("Animasyon baþladýktan kaç saniye sonra aðaca hasar verilecek?")]
    [SerializeField] private float damageDelay = 0.35f;

    [Header("References")]
    [SerializeField] private PlayerAnimationController animationController;

    private TreeHealth currentTree;
    private Coroutine chopRoutine;

    public int AxeDamage => axeDamage;

    private void OnTriggerEnter(Collider other)
    {
        TreeHealth tree = other.GetComponent<TreeHealth>();

        if (tree == null)
            return;

        if (tree.IsChopped)
            return;

        currentTree = tree;

        if (chopRoutine == null)
            chopRoutine = StartCoroutine(ChopLoop());
    }

    private void OnTriggerExit(Collider other)
    {
        TreeHealth tree = other.GetComponent<TreeHealth>();

        if (tree != null && tree == currentTree)
        {
            StopChopping();
        }
    }

    private IEnumerator ChopLoop()
    {
        while (currentTree != null && !currentTree.IsChopped)
        {
            FaceCurrentTree();

            if (animationController != null)
                animationController.PlayChopAnimation();

            // Balta savrulsun, hasar ve ses biraz sonra gelsin.
            yield return new WaitForSeconds(damageDelay);

            if (currentTree == null || currentTree.IsChopped)
                break;

            currentTree.TakeDamage(axeDamage);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayChop();

            Debug.Log("Aðaca hasar verildi. Damage: " + axeDamage);

            if (currentTree == null || currentTree.IsChopped)
                break;

            float remainingTime = chopInterval - damageDelay;

            if (remainingTime > 0f)
                yield return new WaitForSeconds(remainingTime);
            else
                yield return null;
        }

        StopChopping();
    }

    private void StopChopping()
    {
        currentTree = null;

        if (chopRoutine != null)
        {
            StopCoroutine(chopRoutine);
            chopRoutine = null;
        }
    }

    private void FaceCurrentTree()
    {
        if (currentTree == null)
            return;

        Vector3 directionToTree = currentTree.transform.position - transform.position;
        directionToTree.y = 0f;

        if (directionToTree.sqrMagnitude <= 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(directionToTree);
        transform.rotation = targetRotation;
    }

    public void IncreaseAxeDamage(int amount)
    {
        axeDamage += amount;
        Debug.Log("Balta gücü arttý: " + axeDamage);
    }

    public void SetAxeDamage(int value)
    {
        axeDamage = value;
        Debug.Log("Balta gücü yüklendi: " + axeDamage);
    }
}