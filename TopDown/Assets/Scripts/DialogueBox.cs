using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    public bool isOpen = false;

    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;

    public Image portraitImage;
    public AudioSource nextSound;

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null) return;

        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame)
            {
                Choose(1);
            }
            else if (kb.digit2Key.wasPressedThisFrame)
            {
                Choose(2);
            }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen)
            {
                Next();
            }
            else if (nearTalk != null)
            {
                Open(nearTalk);
            }
            else if (nearDoor != null)
            {
                nearDoor.Use();
            }
        }
    }

    // 대화 시작
    public void Open(Talk talk)
    {
        if (isOpen || talk == null) return;

        current = talk;
        index = 0;
        isOpen = true;

        panel.SetActive(true);

        ShowLine();
    }

    // 대사 출력
    void ShowLine()
    {
        if (nextSound != null)
        {
            nextSound.Play();
        }

        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;

        Sprite face = current.lines[index].portrait;

        portraitImage.sprite = face;
        portraitImage.gameObject.SetActive(face != null);

        bool last = index == current.lines.Length - 1;

        if (last && current.choice1 != "")
        {
            ShowChoices();
        }
    }

    // 다음 대사
    void Next()
    {
        index += 1;

        if (index < current.lines.Length)
        {
            ShowLine();
        }
        else
        {
            Talk ended = current;

            Close();

            ended.onEnd.Invoke();
        }
    }

    // 선택지 표시
    void ShowChoices()
    {
        choosing = true;

        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;

        choicePanel.SetActive(true);
    }

    // 선택지 선택
    void Choose(int number)
    {
        Talk chosen = current;

        Close();

        if (number == 1)
        {
            chosen.onChoice1.Invoke();
        }
        else
        {
            chosen.onChoice2.Invoke();
        }
    }

    // 대화 종료
    void Close()
    {
        choosing = false;
        isOpen = false;

        panel.SetActive(false);
        choicePanel.SetActive(false);
    }
}