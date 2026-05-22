using UnityEngine;

public class NPCTrigger : MonoBehaviour
{
    public GameObject dialogBox; // Kéo DialogBox từ Canvas vào đây

    // Hàm này chạy khi người chơi bước vào vùng của NPC
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Kiểm tra nếu là người chơi
        {
            if (dialogBox != null)
            {
                dialogBox.SetActive(true); // Hiện hộp thoại
                // Nếu muốn bắt đầu đối thoại ngay, hãy gọi hàm StartDialogue ở đây
            }
        }
    }

    // Hàm này chạy khi người chơi đi ra xa khỏi NPC
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (dialogBox != null)
            {
                dialogBox.SetActive(false); // Ẩn hộp thoại khi đi xa
            }
        }
    }
}