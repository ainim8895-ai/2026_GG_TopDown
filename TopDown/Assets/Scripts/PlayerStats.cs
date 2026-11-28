
using UnityEngine;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;

    void Start()
    {
        Time.timeScale = 1f;
        Refresh();
    }

    public void Refresh()
    {
        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;

        statText.text = a + b + "\n물약 " + GameData.potions;
    }

    public void AddHp(int amount)
    {
        GameData.hp += amount;

        if (GameData.hp > GameData.maxHp)
        {
            GameData.hp = GameData.maxHp;
        }

        Refresh();
    }

    public void AddAttack(int amount)
    {
        GameData.attack += amount;
        Refresh();
    }

    public void AddPotion(int amount)
    {
        GameData.potions += amount;
        Refresh();
    }

    public void Damage(int amount)
    {
        GameData.hp -= amount;

        if (GameData.hp < 0)
        {
            GameData.hp = 0;
        }

        Refresh();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameData.Reset();
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
