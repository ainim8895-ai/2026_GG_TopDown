
using UnityEngine;
using UnityEngine.SceneManagement;

public class FootstepSound : MonoBehaviour
{
    [Header("발소리 설정")]
    public AudioSource audioSource;

    public AudioClip outsideSound;
    public AudioClip hallwaySound;
    public AudioClip gymSound;

    public float stepInterval = 0.3f;

    private float timer;
    private AudioClip currentSound;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        string sceneName = SceneManager.GetActiveScene().name;

        switch (sceneName)
        {
            case "Stage1":
                currentSound = outsideSound;
                break;

            case "Stage2":
                currentSound = hallwaySound;
                break;

            case "Stage3":
                currentSound = gymSound;
                break;
        }

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        timer = stepInterval;
    }

    void Update()
    {
        if (rb == null || audioSource == null)
            return;

        // 실제 이동 중인지 확인
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        // 정지하면 소리 즉시 중단
        if (!isMoving || currentSound == null)
        {
            audioSource.Stop();
            timer = stepInterval;
            return;
        }

        // 소리가 재생 중이면 다음 발소리 대기
        if (audioSource.isPlaying)
            return;

        timer += Time.deltaTime;

        // 발소리 재생
        if (timer >= stepInterval)
        {
            audioSource.clip = currentSound;
            audioSource.Play();

            timer = 0f;
        }
    }

    void OnDisable()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}
