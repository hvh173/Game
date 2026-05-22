using UnityEngine;
using UnityEngine.SceneManagement;

public class CongChuyenMan1 : MonoBehaviour
{
    [Header("Cấu hình Tên Màn Chơi")]
    [Tooltip("Gõ chính xác tên Scene màn tiếp theo (ví dụ: oke)")]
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