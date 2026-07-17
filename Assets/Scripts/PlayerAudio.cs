using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip footstepSound;
    public AudioClip axeSwingSound;
    public AudioClip axeHitSound;
    public AudioClip treeCutSound;
    public AudioClip woodPickupSound;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlayFootstepSound()
    {
        PlaySound(footstepSound);
    }

    public void PlayAxeSwingSound()
    {
        PlaySound(axeSwingSound);
    }

    public void PlayAxeHitSound()
    {
        PlaySound(axeHitSound);
    }

    public void PlayTreeCutSound()
    {
        PlaySound(treeCutSound);
    }

    public void PlayWoodPickupSound()
    {
        PlaySound(woodPickupSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}