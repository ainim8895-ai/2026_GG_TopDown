
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public Talk dialogue;

    // 한 번 실행했는지 확인
    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            dialogueBox.Open(dialogue);
        }
    }
}
