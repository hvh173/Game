using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuaiLaoGayAI : MonoBehaviour
{
    [Header("Đạn dược")]
    public GameObject sugarPrefab; 
    public Transform firePoint;
    public float fireRate = 1f;  
    private float nextFireTime;

    [Header("Cấu hình Tầm bắn")]
    public float tamBan = 20f; 

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Tính khoảng cách giữa lão và ông
        float khoangCach = Vector2.Distance(transform.position, player.position);

        if (khoangCach <= tamBan)
        {
            Vector3 direction = player.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            firePoint.rotation = Quaternion.Euler(0, 0, angle);

            // 2. NHẢ ĐẠN
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void Shoot()
    {
        if (sugarPrefab != null && firePoint != null)
        {
            Instantiate(sugarPrefab, firePoint.position, firePoint.rotation);
        }
    }
}