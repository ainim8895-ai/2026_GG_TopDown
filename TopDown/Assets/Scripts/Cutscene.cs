
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cutscene : MonoBehaviour
{
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;

    private int index = 0;

    void Start()
    {
        Time.timeScale = 1f;

        if (lines == null || lines.Length == 0)
        {
            Debug.LogError("대사 배열(lines)이 비어 있습니다!");
            return;
        }

        Show();
    }

    void Update()
    {
        if (lines == null || lines.Length == 0)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            index++;

            if (index < lines.Length)
            {
                Show();
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void Show()
    {
        if (index < 0 || index >= lines.Length)
            return;

        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;

        if (picture != null && lines[index].portrait != null)
        {
            picture.sprite = lines[index].portrait;
        }
    }
}
