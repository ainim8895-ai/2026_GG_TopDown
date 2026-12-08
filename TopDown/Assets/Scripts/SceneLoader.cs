
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    // 즉시 씬 전환
    public void LoadScene(string sceneName)
    {
        // 게임 시간 복구
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    // 효과음 재생 후 씬 전환
    public void LoadSceneDelayed(string sceneName)
    {
        StartCoroutine(LoadAfterDelay(sceneName));
    }

    IEnumerator LoadAfterDelay(string sceneName)
    {
        // 게임이 정지되어 있어도 대기
        yield return new WaitForSecondsRealtime(0.5f);

        // 게임 시간 복구
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    // 현재 씬 다시 시작
    public void ReloadScene()
    {
        // 게임 시간 복구
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
