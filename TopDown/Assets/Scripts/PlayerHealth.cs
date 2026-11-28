
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("목숨 설정")]
    public int life = 3;
    public float safeTime = 1f;

    [Header("하트 이미지")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("게임오버 화면")]
    public GameObject bullyGameOverPanel;
    public GameObject teacherGameOverPanel;

    private float safeTimer = 0f;
    private bool isDead = false;

    void Start()
    {
        UpdateHearts();

        bullyGameOverPanel.SetActive(false);
        teacherGameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (safeTimer > 0f)
        {
            safeTimer -= Time.deltaTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || safeTimer > 0f)
            return;

        if (collision.gameObject.CompareTag("Bully"))
        {
            TakeDamage("Bully");
        }
        else if (collision.gameObject.CompareTag("Teacher"))
        {
            TakeDamage("Teacher");
        }
    }

    void TakeDamage(string enemyType)
    {
        life--;

        safeTimer = safeTime;

        UpdateHearts();

        Debug.Log("남은 목숨: " + life);

        if (life <= 0)
        {
            isDead = true;

            if (enemyType == "Bully")
            {
                bullyGameOverPanel.SetActive(true);
            }
            else if (enemyType == "Teacher")
            {
                teacherGameOverPanel.SetActive(true);
            }

            Debug.Log("GAME OVER!");
            isDead = true;
            Time.timeScale = 0f;
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < life)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}
