
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class BGMManager : MonoBehaviour
{
    [System.Serializable]
    public class SceneBGM
    {
        public string sceneName;
        public AudioClip bgm;
    }

    [Header("씬별 배경음")]
    public List<SceneBGM> sceneBGMs = new List<SceneBGM>();

    [Header("게임 오버 배경음")]
    public AudioClip gameOverBGM;

    private static BGMManager instance;
    private AudioSource audioSource;

    private bool isGameOver = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = true;
        audioSource.playOnAwake = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // 게임 최초 실행 시 현재 씬 BGM 재생
        ChangeBGM(SceneManager.GetActiveScene().name);
    }

    // 씬 변경 시 호출
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isGameOver = false;

        ChangeBGM(scene.name);
    }

    // 씬별 BGM 변경
    void ChangeBGM(string sceneName)
    {
        foreach (SceneBGM item in sceneBGMs)
        {
            if (item.sceneName == sceneName)
            {
                if (item.bgm == null)
                {
                    audioSource.Stop();
                    audioSource.clip = null;
                    return;
                }

                if (audioSource.clip != item.bgm ||
                    !audioSource.isPlaying)
                {
                    audioSource.Stop();

                    audioSource.clip = item.bgm;
                    audioSource.loop = true;
                    audioSource.Play();
                }

                return;
            }
        }

        // 해당 씬에 등록된 BGM이 없을 때
        audioSource.Stop();
        audioSource.clip = null;
    }

    // 게임 오버 BGM
    public void PlayGameOverBGM()
    {
        if (isGameOver) return;

        isGameOver = true;

        audioSource.Stop();
        audioSource.clip = gameOverBGM;
        audioSource.loop = true;

        if (gameOverBGM != null)
        {
            audioSource.Play();
        }
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }
}
