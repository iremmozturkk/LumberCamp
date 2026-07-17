using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip chopClip;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip sellClip;
    [SerializeField] private AudioClip upgradeClip;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        Debug.Log("AudioManager hazýr.");
    }

    public void PlayChop()
    {
        PlaySFX(chopClip);
    }

    public void PlayPickup()
    {
        PlaySFX(pickupClip);
    }

    public void PlaySell()
    {
        PlaySFX(sellClip);
    }

    public void PlayUpgrade()
    {
        PlaySFX(upgradeClip);
    }

    private void PlaySFX(AudioClip clip)
    {
        Debug.Log("PlaySFX çaðrýldý. Clip: " + clip);

        if (clip == null)
        {
            Debug.LogWarning("Audio clip boþ!");
            return;
        }

        if (sfxSource == null)
        {
            Debug.LogWarning("SFX Source boþ!");
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}