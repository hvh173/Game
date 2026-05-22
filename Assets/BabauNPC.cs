using UnityEngine;

public class BabauNPC : MonoBehaviour
{
    [Header("Cấu hình Vật phẩm & Boss")]
    public ItemData chiaKhoaData; 
    public GameObject bossLevel1Prefab; 

    [Header("Cấu hình Mở Cổng Hàng Rào")]
    public GameObject hangRao; 
    
    private int buocHoiThoai = 0; 
    private float choMotChut = 0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && buocHoiThoai == 0)
        {
            GameManager.instance.nutVuaBam = 0; 
            
            GameManager.instance.ShowStoryDialogue(
                "Bà Bầu: Ban co the cho toi xem chia khoa cua ban khong", 
                "Toi co chia khoa day roi!", 
                "Toi khong co chia khoa, xin loi!"
            );
            
            buocHoiThoai = 1; 
            choMotChut = 0f; 
        }
    }

    private void Update()
    {
        if (buocHoiThoai == 1) 
        {
            choMotChut += Time.unscaledDeltaTime; 
            if (choMotChut < 0.2f) return; 
        }

        if (buocHoiThoai == 1 && GameManager.instance.nutVuaBam != 0)
        {
            int nutBam = GameManager.instance.nutVuaBam;
            buocHoiThoai = 2;

            // NÚT 1: CHỌN ĐƯA CHÌA KHÓA
            if (nutBam == 1) 
            {
                if (GameManager.instance.CheckHasItem("Chiakhoa"))
                {
                    GameManager.instance.RemoveItem("Chiakhoa");
                    

                    if (hangRao != null)
                    {
                        hangRao.SetActive(false);
                    }

                    GameManager.instance.ShowDialogue(
                        gameObject, 
                        "Bà Bầu: Cam on ban! Hang rao da mo, ban co the di qua cong nay roi!", 
                        "Cam on ban!", 
                        "Cut di!", 
                        true
                    );
                }
                else
                {
                    GameManager.instance.TruSanity(10); 
                    KichHoatBaoDongAndBoss("Warning!!!!Khong co chia khoa, trieu hoi Boss");
                }
            }
            else if (nutBam == 2) 
            {
                GameManager.instance.TruSanity(10);
                KichHoatBaoDongAndBoss("Bà Bầu: Cau khong co chia khoa, khong the di qua cong nay! Còi báo động vang lên... BOSS LEVEL 1 XUẤT HIỆN!");
            }
            else if (nutBam == 3)
            {
                buocHoiThoai = 0; 
            }
        }
    }

    private void KichHoatBaoDongAndBoss(string cauThongBao)
    {
        GameManager.instance.ShowStoryDialogue(cauThongBao, "ỨNG CHIẾN!", "CHIẾN ĐẤU!");
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && GameManager.instance.dautruong != null)
        {
            GameManager.instance.vitricu = player.transform.position; 
            
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero; 
                rb.position = GameManager.instance.dautruong.position; 
            }
            player.transform.position = GameManager.instance.dautruong.position;
            
            Vector2 huongNgauNhien = Random.insideUnitCircle.normalized;
            Vector3 spawnPos = GameManager.instance.dautruong.position + (Vector3)(huongNgauNhien * 4f); 
            
            if (bossLevel1Prefab != null)
            {
                Instantiate(bossLevel1Prefab, spawnPos, Quaternion.identity);
            }
        }
    }
}