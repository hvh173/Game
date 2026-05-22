using UnityEngine;

public class EnemyAI:MonoBehaviour
{
    [Header("Chỉ số Quái / Boss")]
    public float speed = 2.5f;          
    public int damage = 1;              
    public float knockbackForce = 15f; 

    private Transform player;
    private Rigidbody2D rb; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return; 

        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * speed;
    }

    // 1. DÀNH CHO BOSS 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GaySatThuongChoPlayer(collision.gameObject);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GaySatThuongChoPlayer(collision.gameObject);
        }
    }


    private void GaySatThuongChoPlayer(GameObject playerObj)
    {
        // Trừ máu Player thông qua GameManager
        if (GameManager.instance != null) 
        {
            GameManager.instance.TakeDamage(damage);
        }

        PlayerMove playerScript = playerObj.GetComponent<PlayerMove>();
        if (playerScript != null)
        {
            Vector2 knockbackDir = (playerObj.transform.position - transform.position).normalized;
            playerScript.Knockback(knockbackDir * knockbackForce, 0.3f); 
        }
    }
}