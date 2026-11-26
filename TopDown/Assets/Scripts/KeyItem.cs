
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public SFXManager sfxManager;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            // 열쇠 획득 효과음
            if (sfxManager != null)
            {
                sfxManager.PlayKeySound();
            }

            // 열쇠 오브젝트 제거
            Destroy(gameObject);
        }
    }
}
