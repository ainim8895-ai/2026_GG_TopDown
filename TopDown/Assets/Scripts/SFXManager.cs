
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Heartbeat Audio Source")]
    public AudioSource heartbeatAudioSource;

    [Header("Item Sound")]
    public AudioClip keySound;

    [Header("Door Sound")]
    public AudioClip doorOpenSound;
    public AudioClip doorCloseSound;

    [Header("Character Sound")]
    public AudioClip heartbeatSound;
    public AudioClip footstepSound;

    [Header("UI Sound")]
    public AudioClip clickSound;

    // 열쇠 획득
    public void PlayKeySound()
    {
        if (keySound != null)
            audioSource.PlayOneShot(keySound);
    }

    // 문 열기
    public void PlayDoorOpenSound()
    {
        if (doorOpenSound != null)
            audioSource.PlayOneShot(doorOpenSound);
    }

    // 문 닫기
    public void PlayDoorCloseSound()
    {
        if (doorCloseSound != null)
            audioSource.PlayOneShot(doorCloseSound);
    }

    // 남주 근처에서 두근거림 시작
    public void SetHeartbeat(bool isNear)
    {
        if (heartbeatAudioSource == null ||
            heartbeatSound == null)
            return;

        if (isNear)
        {
            if (!heartbeatAudioSource.isPlaying)
            {
                heartbeatAudioSource.clip = heartbeatSound;
                heartbeatAudioSource.loop = true;
                heartbeatAudioSource.Play();
            }
        }
        else
        {
            heartbeatAudioSource.Stop();
        }
    }

    // 발걸음
    public void PlayFootstepSound()
    {
        if (footstepSound != null)
            audioSource.PlayOneShot(footstepSound);
    }

    // 버튼 클릭
    public void PlayClickSound()
    {
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }

    void OnDisable()
    {
        if (heartbeatAudioSource != null)
            heartbeatAudioSource.Stop();
    }
}
