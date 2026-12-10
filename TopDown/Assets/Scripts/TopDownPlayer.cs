
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TopDownPlayer : MonoBehaviour
{
    [Header("기본 설정")]
    public DialogueBox dialogueBox;
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;

    [Header("기본 이동 스프라이트")]
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    [Header("당황 애니메이션")]
    public Sprite[] worriedDownSprites;
    public Sprite[] worriedUpSprites;
    public Sprite[] worriedLeftSprites;
    public Sprite[] worriedRightSprites;

    [Header("적 감지 설정")]
    public Transform[] enemies;
    public float worriedDistance = 3f;

    [Header("얼굴 붉어짐 애니메이션")]
    public Sprite[] blushDownSprites;
    public Sprite[] blushUpSprites;
    public Sprite[] blushLeftSprites;
    public Sprite[] blushRightSprites;

    [Header("남주 감지 설정")]
    public Transform maleCharacter;
    public float blushDistance = 3f;

    [Header("효과음 설정")]
    public SFXManager sfxManager;

    [Header("발소리 설정")]
    public AudioSource footstepSource;
    public AudioClip outsideSound;
    public AudioClip hallwaySound;
    public AudioClip gymSound;
    public float stepInterval = 0.3f;

    private AudioClip currentFootstep;
    private float footstepTimer = 0f;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Sprite[] currentSprites;

    private int frameIndex = 0;
    private float frameTimer = 0f;
    private int currentState = 0;

    // 0 = 기본
    // 1 = 당황
    // 2 = 얼굴 붉어짐

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        // 현재 씬에 맞는 발소리 선택
        string sceneName = SceneManager.GetActiveScene().name;

        switch (sceneName)
        {
            case "Stage1":
                currentFootstep = outsideSound;
                break;

            case "Stage2":
                currentFootstep = hallwaySound;
                break;

            case "Stage3":
                currentFootstep = gymSound;
                break;
        }

        // 발소리 AudioSource 설정
        if (footstepSource != null)
        {
            footstepSource.playOnAwake = false;
            footstepSource.loop = false;
        }
    }

    // 이동 입력
    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        if (input.magnitude < 0.2f)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = input;

        // 마지막 이동 방향 저장
        if (Mathf.Abs(input.y) > Mathf.Abs(input.x))
        {
            facingDir = input.y > 0
                ? Vector2.up
                : Vector2.down;
        }
        else
        {
            facingDir = input.x > 0
                ? Vector2.right
                : Vector2.left;
        }
    }

    void Update()
    {
        // 대화 중 이동 정지
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            moveInput = Vector2.zero;
        }

        // 거리 확인
        bool isBlushing = IsMaleNearby();
        bool isWorried = IsEnemyNearby();

        // 남주 근처에서 심장 박동 재생
        if (sfxManager != null)
        {
            sfxManager.SetHeartbeat(isBlushing);
        }

        // 발소리 재생
        UpdateFootsteps();

        // 상태 결정: 남주 반응 우선
        int newState = 0;

        if (isBlushing)
            newState = 2;
        else if (isWorried)
            newState = 1;

        // 상태 변경 시 애니메이션 초기화
        if (newState != currentState)
        {
            currentState = newState;
            frameIndex = 0;
            frameTimer = 0f;
        }

        // 방향별 스프라이트 선택
        if (facingDir == Vector2.up)
        {
            currentSprites = GetSprites(
                blushUpSprites,
                worriedUpSprites,
                upSprites
            );
        }
        else if (facingDir == Vector2.down)
        {
            currentSprites = GetSprites(
                blushDownSprites,
                worriedDownSprites,
                downSprites
            );
        }
        else if (facingDir == Vector2.left)
        {
            currentSprites = GetSprites(
                blushLeftSprites,
                worriedLeftSprites,
                leftSprites
            );
        }
        else
        {
            currentSprites = GetSprites(
                blushRightSprites,
                worriedRightSprites,
                rightSprites
            );
        }

        if (currentSprites == null || currentSprites.Length == 0)
            return;

        // 움직일 때만 애니메이션 재생
        if (moveInput.magnitude >= 0.2f)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex++;

                if (frameIndex >= currentSprites.Length)
                    frameIndex = 0;
            }
        }
        else
        {
            // 정지하면 해당 방향의 첫 번째 이미지 고정
            frameIndex = 0;
            frameTimer = 0f;
        }

        sr.sprite = currentSprites[frameIndex];
    }

    // 발소리 재생
    void UpdateFootsteps()
    {
        // 움직이지 않을 때
        if (moveInput.magnitude < 0.2f)
        {
            footstepTimer = 0f;

            if (footstepSource != null)
                footstepSource.Stop();

            return;
        }

        // 발소리 또는 AudioSource가 없으면 중단
        if (currentFootstep == null || footstepSource == null)
            return;

        // 이미 발소리가 재생 중이면 다음 소리 대기
        if (footstepSource.isPlaying)
            return;

        footstepTimer += Time.deltaTime;

        // 발소리 재생
        if (footstepTimer >= stepInterval)
        {
            footstepSource.clip = currentFootstep;
            footstepSource.Play();

            footstepTimer = 0f;
        }
    }

    // 상태에 맞는 스프라이트 선택
    Sprite[] GetSprites(
        Sprite[] blush,
        Sprite[] worried,
        Sprite[] normal
    )
    {
        if (currentState == 2 &&
            blush != null && blush.Length > 0)
            return blush;

        if (currentState == 1 &&
            worried != null && worried.Length > 0)
            return worried;

        return normal;
    }

    void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = moveInput * moveSpeed;
    }

    // 남주 감지
    bool IsMaleNearby()
    {
        if (maleCharacter == null ||
            !maleCharacter.gameObject.activeInHierarchy)
            return false;

        float distance = Vector2.Distance(
            transform.position,
            maleCharacter.position
        );

        return distance <= blushDistance;
    }

    // 적 감지
    bool IsEnemyNearby()
    {
        if (enemies == null)
            return false;

        foreach (Transform enemy in enemies)
        {
            if (enemy == null ||
                !enemy.gameObject.activeInHierarchy)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.position
            );

            if (distance <= worriedDistance)
                return true;
        }

        return false;
    }

    void OnDisable()
    {
        if (footstepSource != null)
            footstepSource.Stop();

        if (sfxManager != null)
            sfxManager.SetHeartbeat(false);
    }
}
