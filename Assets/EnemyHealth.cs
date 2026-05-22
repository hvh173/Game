using UnityEngine;
using UnityEngine.UI; // Bắt buộc giữ để dùng lớp Image

public class EnemyHealth : MonoBehaviour
{
    public int maxHP = 20; 
    private int currentHP;

    [Header("Kết nối UI Thanh Máu")]
    public Image healthFillImage; 
    void Start()
    {
        currentHP = maxHP; 
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = 1f;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        Debug.Log("Máu Boss còn: " + currentHP);
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = (float)currentHP / maxHP;
        }
        
        if (currentHP <= 0)
        {
            Die();
        }
    }

   void Die()
    {
        Debug.Log("Quái đã chết!");
        
        if (GameManager.instance != null)
        {
            if (GameManager.instance.vitricu != Vector3.zero && GameManager.instance.vitricu != new Vector3(0,0,0))
            {
                GameManager.instance.ChienThangVeLang();
            }
          
        }
        Destroy(gameObject); 
    }
}