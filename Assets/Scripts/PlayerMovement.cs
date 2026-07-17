using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    public float footstepInterval = 0.4f;

    private PlayerAudio playerAudio;
    private float footstepTimer = 0f;

    void Start()
    {
        playerAudio = GetComponent<PlayerAudio>();
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);

        if (moveDirection.magnitude > 0.1f)
        {
            moveDirection.Normalize();

            transform.position += moveDirection * moveSpeed * Time.deltaTime;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            PlayFootstepWhileMoving();
        }
        else
        {
            footstepTimer = 0f;
        }
    }

    private void PlayFootstepWhileMoving()
    {
        footstepTimer += Time.deltaTime;

        if (footstepTimer >= footstepInterval)
        {
            if (playerAudio != null)
            {
                playerAudio.PlayFootstepSound();
            }

            footstepTimer = 0f;
        }
    }
}