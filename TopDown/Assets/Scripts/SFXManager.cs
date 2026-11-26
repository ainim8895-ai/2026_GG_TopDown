
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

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
        audioSource.PlayOneShot(keySound);
    }

    // 문 열기
    public void PlayDoorOpenSound()
    {
        audioSource.PlayOneShot(doorOpenSound);
    }

    // 문 닫기
    public void PlayDoorCloseSound()
    {
        audioSource.PlayOneShot(doorCloseSound);
    }

    // 심장 박동
    public void PlayHeartbeatSound()
    {
        audioSource.PlayOneShot(heartbeatSound);
    }

    // 발걸음
    public void PlayFootstepSound()
    {
        audioSource.PlayOneShot(footstepSound);
    }

    // 버튼 클릭
    public void PlayClickSound()
    {
        audioSource.PlayOneShot(clickSound);
    }
}
