using UnityEngine;
using UnityEngine.InputSystem;
public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (panel.activeSelf) { Resume(); }
            else if (Time.timeScale > 0f)
            {
                panel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
    public void Resume()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}
