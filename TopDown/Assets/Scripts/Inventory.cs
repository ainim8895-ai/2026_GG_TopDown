
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("열쇠 설정")]
    public int keys = 0;

    [Header("열쇠 이미지")]
    public GameObject[] keyIcons;

    void Start()
    {
        UpdateKeyIcons();
    }

    // 열쇠 획득
    public void AddKey()
    {
        keys++;
        UpdateKeyIcons();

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
        UpdateKeyIcons();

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
}
