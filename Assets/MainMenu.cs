using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện bắt buộc để chuyển màn chơi

public class MainMenu : MonoBehaviour
{
    // Hàm này sẽ chạy khi người chơi bấm nút PLAY
    public void PlayGame()
    {
        // Chuyển sang màn chơi tiếp theo trong danh sách (Scene index + 1)
        // Hoặc bạn có thể gõ thẳng tên Scene vào: SceneManager.LoadScene("TenManChoiCuaBan");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }


    // Hàm này sẽ chạy khi người chơi bấm nút QUIT
    public void QuitGame()
    {
        Debug.Log("Da thoat game!");
        Application.Quit(); // Lệnh thoát game (Chỉ có tác dụng khi đã xuất file .exe/.apk)
    }
}