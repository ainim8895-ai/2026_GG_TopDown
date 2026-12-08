
using UnityEngine;

public class ShadowMotion : MonoBehaviour
{
    [Header("캐릭터 연결")]
    public Transform player;
    public Rigidbody2D rb;
    public SpriteRenderer shadowRenderer;

    [Header("방향별 그림자")]
    public Sprite frontShadow;
    public Sprite backShadow;
    public Sprite rightShadow;
    public Sprite leftShadow;

    [Header("움직임 설정")]
    public float moveSpeed = 10f;
    public float shakeAmount = 0.025f;
    public float scaleAmount = 0.04f;

    [Header("방향 판정")]
    public float directionThreshold = 0.05f;

    private Vector3 startPosition;
    private Vector3 startScale;

    // 마지막으로 바라본 방향
    private string currentDirection = "Front";

    void Start()
    {
        startPosition = transform.localPosition;
        startScale = transform.localScale;

        UpdateShadow();
    }

    void Update()
    {
        if (rb == null || shadowRenderer == null) return;

        Vector2 velocity = rb.linearVelocity;

        bool isMoving = velocity.magnitude > directionThreshold;

        // 이동 방향 기억
        if (isMoving)
        {
            if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
            {
                currentDirection = velocity.x > 0 ? "Right" : "Left";
            }
            else
            {
                currentDirection = velocity.y > 0 ? "Back" : "Front";
            }
        }

        // 방향별 그림자 적용
        UpdateShadow();

        // 걷는 동안 그림자 흔들림
        if (isMoving)
        {
            float wave = Mathf.Sin(Time.time * moveSpeed);

            transform.localPosition = startPosition +
                new Vector3(wave * shakeAmount, 0, 0);

            float scale = 1f + Mathf.Abs(wave) * scaleAmount;

            transform.localScale = new Vector3(
                startScale.x * scale,
                startScale.y * (1f - scaleAmount * 0.3f),
                startScale.z
            );
        }
        else
        {
            // 멈추면 원래 위치와 크기로 복귀
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                startPosition,
                Time.deltaTime * 10f
            );

            transform.localScale = Vector3.Lerp(
                transform.localScale,
                startScale,
                Time.deltaTime * 10f
            );
        }
    }

    void UpdateShadow()
    {
        switch (currentDirection)
        {
            case "Front":
                shadowRenderer.sprite = frontShadow;
                break;

            case "Back":
                shadowRenderer.sprite = backShadow;
                break;

            case "Right":
                shadowRenderer.sprite = rightShadow;
                break;

            case "Left":
                shadowRenderer.sprite = leftShadow;
                break;
        }
    }
}
