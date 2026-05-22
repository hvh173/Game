using UnityEngine;

public class ChestEvent : MonoBehaviour
{
    [Header("Cấu hình Quái Rương")]
    public GameObject enemyPrefab; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.ShowDialogue(
                gameObject, 
                "Ngươi đang đứng trước một thứ cám dỗ. Hãy chọn niềm tin của ngươi:",
                "Ta chứa đầy vàng bạc, mở ra sẽ giàu to.",
                "Ta mang lời nguyền độc, chạm vào hóa tàn tro.",
                false
            );
        }
    }

    public void TrieuHoiQuaiVat()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && GameManager.instance.dautruong != null)
        {
            GameManager.instance.vitricu = player.transform.position; 
            player.transform.position = GameManager.instance.dautruong.position;

            Vector2 huongNgauNhien = Random.insideUnitCircle.normalized; 
            float khoangCach = Random.Range(3f, 5f); 
            Vector3 spawnPos = player.transform.position + (Vector3)(huongNgauNhien * khoangCach);

            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}