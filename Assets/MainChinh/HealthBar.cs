using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthBar : MonoBehaviour
{
    [Header("Cài đặt Máu")]
    public int health = 100;
    public int maxHealth = 100;

    [Header("Cài đặt Hình ảnh")]
    public GameObject heartPrefab; 
    public Sprite fullHeart;   // Kéo tim đỏ vào
    public Sprite halfHeart;   // Kéo nửa tim vào
    public Sprite emptyHeart;  // Kéo tim đen vào

    private List<Image> heartImages = new List<Image>();

    void Start()
    {
        // Khởi tạo số lượng tim dựa trên maxHealth (100 máu / 20 = 5 tim)
        for (int i = 0; i < maxHealth / 20; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, transform);
            heartImages.Add(newHeart.GetComponent<Image>());
        }
    }

    void Update()
    {
        for (int i = 0; i < heartImages.Count; i++)
        {
            // Mốc máu của trái tim hiện tại (ví dụ tim thứ 1 là mốc 20, tim thứ 2 là 40...)
            int heartBoundary = (i + 1) * 20;

            if (health >= heartBoundary)
            {
                // Máu lớn hơn mốc -> Tim đầy
                heartImages[i].sprite = fullHeart;
            }
            else if (health >= heartBoundary - 10)
            {
                // Máu thiếu 10 đơn vị so với mốc -> Nửa tim
                heartImages[i].sprite = halfHeart;
            }
            else
            {
                // Còn lại -> Tim rỗng
                heartImages[i].sprite = emptyHeart;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);
    }
}