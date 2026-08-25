using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip crackEggClip;


    [SerializeField] private AudioClip pickupClip;


    private bool hasPlayEffectSound = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public bool HasPlayEffectSound()
    {
        return hasPlayEffectSound;
    }

    public void SetHasPlayEffectSound(bool value)
    {
        hasPlayEffectSound = value;
    }


    void Start()
    {
        effectSource.Stop();
        hasPlayEffectSound = true;
    }

    public void PlayJumpClip()
    {
        if (hasPlayEffectSound) effectSource.PlayOneShot(jumpClip);
    }

    public void PlayTapClip()
    {
        if (hasPlayEffectSound) effectSource.PlayOneShot(tapClip);
    }

    public void PlayHurtClip()
    {
        if (hasPlayEffectSound) effectSource.PlayOneShot(hurtClip);
    }

    public void PlayCrackEggClip()
    {
        if (hasPlayEffectSound) effectSource.PlayOneShot(crackEggClip);
    }


    public void PlayCoinClip()
    {
        Debug.Log("=== HÀM TIẾNG XU ĐÃ ĐƯỢC GỌI! ===");

        if (pickupClip != null && effectSource != null && hasPlayEffectSound)
        {
            effectSource.PlayOneShot(pickupClip);
        }
    }
}