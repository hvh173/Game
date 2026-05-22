using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SugarDan: MonoBehaviour
{
    public float speed = 6f;
    public int damage = 2;  

    public float rangeTime = 3f;

    void Start()
    {
        Destroy(gameObject, rangeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.TakeDamage(damage);
            Destroy(gameObject); 
        }
    }
}