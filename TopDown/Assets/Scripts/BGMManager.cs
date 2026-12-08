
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

        audioSource.loop = true;
        audioSource.playOnAwake = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        ChangeBGM(SceneManager.GetActiveScene().name);
    }

    // 씬이 변경되면 해당 씬의 BGM 재생
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isGameOver = false;
        ChangeBGM(scene.name);
    }

    // 씬별 일반 BGM
    void ChangeBGM(string sceneName)
    {
        foreach (SceneBGM item in sceneBGMs)
        {
            if (item.sceneName == sceneName)
            {
                if (audioSource.clip != item.bgm)
                {
                    audioSource.Stop();
                    audioSource.clip = item.bgm;
                    audioSource.Play();
                }
                else if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }

                return;
            }
        }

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
