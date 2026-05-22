using UnityEngine;

public class LaoGayNPC : MonoBehaviour
{
    public ItemData diaCD; 
    public GameObject quaiVatLaoGayPrefab; 
    private int buocHoiThoai = 0; 
    private float choMotChut = 0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && buocHoiThoai == 0)
        {
            GameManager.instance.nutVuaBam = 0;
            GameManager.instance.ShowStoryDialogue("Lão Gầy: Hãy cho tôi đường đi...", "Đưa đường cho lão", "Từ chối");
            buocHoiThoai = 1; 
        }
    }

    private void Update()
    {
        if (buocHoiThoai == 1) 
        {
            choMotChut += Time.unscaledDeltaTime; 
            if (choMotChut < 0.2f) return; 
        }
        if (buocHoiThoai == 1 && Time.timeScale == 1f && GameManager.instance.nutVuaBam != 0)
        {
            buocHoiThoai = 2;
            if (GameManager.instance.nutVuaBam == 1) 
            {
                if (GameManager.instance.CheckHasItem("Đường"))
                {
                    GameManager.instance.RemoveItem("Đường"); 
                    GameManager.instance.AddItem(diaCD);
                    GameManager.instance.ShowDialogue(gameObject, "Lão Gầy: Cảm ơn. Ta gửi cậu thứ này.", "Cảm ơn!", "Cút ra lão già", true);
                }
                else
                {
                    GameManager.instance.TruSanity(10); 
                    HoaDien("Lão Gầy: Ngươi dám lừa ta? CHẾT ĐI!!!");
                }
            }
            else if (GameManager.instance.nutVuaBam == 2) 
            {
                GameManager.instance.TruSanity(10);
                HoaDien("Lão Gầy: Đồ keo kiệt! CHẾT ĐI!!!");
            }
            else if (GameManager.instance.nutVuaBam == 3)
            {
                buocHoiThoai = 0; 
            }
        }
    }

    private void HoaDien(string cauChui)
    {
        GameManager.instance.ShowStoryDialogue(cauChui, "!!!!", "!!!");
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && GameManager.instance.dautruong != null)
        {
            GameManager.instance.vitricu = player.transform.position; 
            player.transform.position = GameManager.instance.dautruong.position;
            
            Vector2 huongNgauNhien = Random.insideUnitCircle.normalized;
            Vector3 spawnPos = player.transform.position + (Vector3)(huongNgauNhien * 5f);
            Instantiate(quaiVatLaoGayPrefab, spawnPos, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}

