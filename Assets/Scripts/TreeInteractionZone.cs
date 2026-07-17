using UnityEngine;

public class TreeInteractionZone : MonoBehaviour
{
    private bool playerInRange = false;

    private TreeHealth treeHealth;
    private PlayerAxe playerAxe;
    private PlayerAudio playerAudio;
    private PlayerAxeVisual playerAxeVisual;
    private PlayerAxeSwing playerAxeSwing;

    private float attackTimer = 0f;
    public float attackInterval = 0.6f;

    void Start()
    {
        treeHealth = GetComponent<TreeHealth>();
    }

    void Update()
    {
        if (playerInRange && playerAxe != null && Input.GetKey(KeyCode.E))
        {
            if (playerAxeVisual != null)
            {
                playerAxeVisual.ShowAxe();
            }

            attackTimer += Time.deltaTime;

            if (attackTimer >= attackInterval)
            {
                if (playerAxeSwing != null)
                {
                    playerAxeSwing.PlaySwing();
                }

                if (playerAudio != null)
                {
                    playerAudio.PlayAxeSwingSound();
                }

                treeHealth.TakeDamage(playerAxe.axeDamage);

                if (playerAudio != null)
                {
                    playerAudio.PlayAxeHitSound();
                }

                attackTimer = 0f;
            }
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            HideAxeAndResetAttack();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            playerAxe = other.GetComponent<PlayerAxe>();
            playerAudio = other.GetComponent<PlayerAudio>();
            playerAxeVisual = other.GetComponent<PlayerAxeVisual>();
            playerAxeSwing = other.GetComponent<PlayerAxeSwing>();

            Debug.Log("Oyuncu aðaca yaklaþtý. E tuþuna basýlý tutarak aðacý kesebilirsin.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            HideAxeAndResetAttack();

            playerAxe = null;
            playerAudio = null;
            playerAxeVisual = null;
            playerAxeSwing = null;

            Debug.Log("Oyuncu aðaçtan uzaklaþtý.");
        }
    }

    private void HideAxeAndResetAttack()
    {
        attackTimer = 0f;

        if (playerAxeVisual != null)
        {
            playerAxeVisual.HideAxe();
        }
    }
}