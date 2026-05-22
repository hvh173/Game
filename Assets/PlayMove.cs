using System.Collections;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f; 
    public GameObject bulletPrefab; 
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr; 

    private float stunTimer = 0f; 
    private Vector2 movementInput; 

    [Header("Roll / Dash Settings")]
    [SerializeField] private float rollSpeed = 12f;
    [SerializeField] private float rollDuration = 0.3f;   // Thời gian thực hiện cú lăn
    [SerializeField] private float rollCooldown = 0.8f;   // Thời gian hồi chiêu
    
    private bool canRoll = true;
    private bool isRolling = false;
    private Vector2 rollDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isRolling) return;
        if (stunTimer > 0)
        {
            stunTimer -= Time.deltaTime;
            movementInput = Vector2.zero; 
            return; 
        }

        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && canRoll && movementInput != Vector2.zero)
        {
            StartCoroutine(RollRoutine());
            return; 
        }

        if (anim != null) 
        {
            anim.SetFloat("Speed", movementInput.sqrMagnitude);
        }

        if (movementInput.x > 0) 
        {
            sr.flipX = false; // Nhìn sang phải
        } 
        else if (movementInput.x < 0) 
        {
            sr.flipX = true;
        }

        // --- BẮN SÚNG ---
        if (Input.GetMouseButtonDown(0)) 
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0; 
            Vector3 aimDir = (mousePos - transform.position).normalized;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }
    }

    void FixedUpdate()
    {
        if (isRolling) return;

        if (stunTimer <= 0)
        {
            rb.velocity = movementInput.normalized * speed;
        }
        else 
        {
            if (rb.velocity.magnitude > 15f)
            {
                rb.velocity = rb.velocity.normalized * 15f;
            }
        }
    }


    private IEnumerator RollRoutine()
    {
        canRoll = false;
        isRolling = true;
        stunTimer = 0f; 
        rollDirection = movementInput.normalized;

        float elapsedTime = 0f;
        
    
        float rotationSign = rollDirection.x != 0 ? -Mathf.Sign(rollDirection.x) : (sr.flipX ? 1f : -1f);

        while (elapsedTime < rollDuration)
        {
            rb.velocity = rollDirection * rollSpeed;

            float rotationAmount = rotationSign * (360f / rollDuration) * Time.deltaTime;
            transform.Rotate(0, 0, rotationAmount);

            elapsedTime += Time.deltaTime;
            yield return null; 
        }

        transform.rotation = Quaternion.identity;
        rb.velocity = Vector2.zero;
        isRolling = false;
        yield return new WaitForSeconds(rollCooldown);
        canRoll = true;
    }

   public void Knockback(Vector2 force, float stunDuration)
    {
        if (isRolling) return; 
        stunTimer = stunDuration; 
        rb.velocity = Vector2.zero; 
        rb.AddForce(force, ForceMode2D.Impulse);
    }
}