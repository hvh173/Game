using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 3f;
    public int damage = 5; 

    void Start()
    {
        GetComponent<Rigidbody2D>().velocity = transform.right * speed;
        Destroy(gameObject, 1f); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đụng trúng đứa có mác Quái vật
        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth mauQuai = collision.GetComponent<EnemyHealth>();
            if (mauQuai != null)
            {
                mauQuai.TakeDamage(damage); 
            }
            Destroy(gameObject); 
        }
    }
}