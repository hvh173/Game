using UnityEngine;
using UnityEngine.SceneManagement;

public class CongChuyenMan : MonoBehaviour
{
    public string tenMan2; 

    private bool daChuyenMan = false; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !daChuyenMan)
        {
            daChuyenMan = true; 
            Time.timeScale = 1f;
            Debug.Log("Đang tải màn chơi: " + tenMan2);
            SceneManager.LoadScene(tenMan2);
        }
    }
}