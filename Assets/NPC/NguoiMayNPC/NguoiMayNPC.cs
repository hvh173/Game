using UnityEngine;
using System.Collections;

public class NguoiMayNPC : MonoBehaviour
{
    [Header("Cấu hình Vật phẩm Rơi ra")]
    public GameObject loiNangLuongPrefab; // Kéo thả Prefab vật phẩm vào đây

    // Mảng ký tự lỗi hệ thống tạo hiệu ứng Glitch u ám
    private string[] glitchChars = { "@", "#", "$", "%", "[ERR_0x23]", "&", "*", "SYSTEM_LAG" };
    
    private int buocHoiThoai = 0; 
    private float choMotChut = 0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Khi Player chạm vào NPC lần đầu
        if (collision.CompareTag("Player") && buocHoiThoai == 0)
        {
            GameManager.instance.nutVuaBam = 0; 
            
            // Bật bảng thoại của Bà Bầu lên
            GameManager.instance.ShowStoryDialogue(
                "Robot: CẢNH BÁO! Khu vực nguy hiểm. Xác minh danh tính người điều khiển. Hãy chọn giao thức an toàn của phi thuyền không gian Aurora:", 
                "Giao thức 04: Kích hoạt lá chắn năng lượng và xả khí độc khu nhiễm khuẩn.", 
                "Giao thức 09: Tự hủy lò phản ứng hạt nhân để đồng quy vu tận."
            );
            
            buocHoiThoai = 1; 
            choMotChut = 0f; 

            // Sử dụng hiệu ứng chữ chạy glitch
            StartCoroutine(TypewriterGlitchEffect("Robot: CẢNH BÁO! Khu vực nguy hiểm. Xác minh danh tính người điều khiển. Hãy chọn giao thức an toàn của phi thuyền không gian Aurora:"));
        }
    }

    private void Update()
    {
        // Khóa chống double click nhầm nút trong 0.2 giây đầu
        if (buocHoiThoai == 1) 
        {
            choMotChut += Time.unscaledDeltaTime; 
            if (choMotChut < 0.2f) return; 
        }

        // Nếu đang ở bước thoại 1 và người chơi đã bấm nút
        if (buocHoiThoai == 1 && GameManager.instance.nutVuaBam != 0)
        {
            int nutBam = GameManager.instance.nutVuaBam;
            buocHoiThoai = 2; // Chuyển sang bước kết thúc thoại

            // --- NÚT 1: CỨ BẤM LÀ RƠI ĐỒ, KHÔNG CHECK CHÌA KHÓA ---
            if (nutBam == 1)
            {
                SpawnLoiNangLuong(); // Rơi vật phẩm luôn tại chỗ

                GameManager.instance.ShowDialogue(
                    gameObject, 
                    "Robot: Đây là lõi năng lượng bạn hãy đi đến cánh cửa và thoát ra.", 
                    "Cảm ơn bạn!!", 
                    "Chet m đi!", 
                    true
                );
                StartCoroutine(TypewriterGlitchEffect("Robot: Đây là lõi năng lượng bạn hãy đi đến cánh cửa và thoát ra."));

                Destroy(gameObject); // Xóa NPC sau khi đã cho đồ thành công
            }
            // --- NÚT 2: PHÁT NỔ -> TRỪ 5 TIM + RƠI ĐỒ + XÓA BOSS ĐẤU TRƯỜNG ---
            else if (nutBam == 2)
            {
                // 1. Rơi vật phẩm xuống đất
                SpawnLoiNangLuong(); 

                // 2. Trừ thẳng 5 tim (Sử dụng hàm TakeDamage tương đương với 5 đơn vị máu của bạn)
                if (GameManager.instance != null)
                {
                    GameManager.instance.TakeDamage(5); 
                    GameManager.instance.HienThongBao("Robot PHÁT NỔ! Bạn bị mất 5 tim!");
                }
                
                // 3. Hiện hội thoại thông báo vụ nổ
                GameManager.instance.ShowStoryDialogue(
                    "BÙM!!! Hệ thống tự hủy kích hoạt, một vụ nổ lớn xảy ra khiến bạn mất 5 tim! Nhưng dường như có thứ gì đó đã rơi ra từ đống đổ nát...", 
                    "Chết tiệt!", 
                    "Đáng đời!"
                );
                
                // 4. Xóa NPC ngay lập tức, không dịch chuyển đi đấu trường nữa
                Destroy(gameObject); 
            }
        }
    }

    IEnumerator TypewriterGlitchEffect(string fullText)
    {
        GameManager.instance.questionText.text = "";
        for (int i = 0; i < fullText.Length; i++)
        {
            if (Random.value < 0.1f)
            {
                GameManager.instance.questionText.text += glitchChars[Random.Range(0, glitchChars.Length)];
                yield return new WaitForSecondsRealtime(0.01f);
            }
            GameManager.instance.questionText.text += fullText[i];
            yield return new WaitForSecondsRealtime(0.02f);
        }
    }

    public void SpawnLoiNangLuong()
    {
        if (loiNangLuongPrefab != null)
        {
            Instantiate(loiNangLuongPrefab, transform.position, Quaternion.identity);
            Debug.Log("Vật phẩm đã rơi xuống đất sau vụ nổ!");
        }
    }
}