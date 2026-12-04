
using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    [Header("열쇠 설정")]
    public int keys = 0;

    [Header("열쇠 텍스트")]
    public TMP_Text keyText;

    [Header("열쇠 이미지")]
    public GameObject[] keyIcons;

    void Start()
    {
        keys = GameData.keys;
        UpdateKeyIcons();
        UpdateKeyText();
    }

    // 열쇠 획득
    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;

        UpdateKeyIcons();
        UpdateKeyText();

        Debug.Log("열쇠 획득! 현재 개수: " + keys);
    }

    // 열쇠 사용
    public bool UseKeys(int amount)
    {
        if (keys < amount)
        {
            Debug.Log("열쇠가 부족합니다!");
            return false;
        }

        keys -= amount;
        GameData.keys = keys;

        UpdateKeyIcons();
        UpdateKeyText();

        Debug.Log("열쇠 사용! 남은 개수: " + keys);
        return true;
    }

    // 열쇠 아이콘 갱신
    void UpdateKeyIcons()
    {
        for (int i = 0; i < keyIcons.Length; i++)
        {
            if (keyIcons[i] != null)
                keyIcons[i].SetActive(i < keys);
        }
    }

    // 열쇠 텍스트 갱신
    void UpdateKeyText()
    {
        if (keyText != null)
            keyText.text = "열쇠 " + keys;
    }
}
