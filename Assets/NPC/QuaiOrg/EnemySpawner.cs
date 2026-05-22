using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Cài đặt số lượng")]
    public GameObject enemyPrefab;    
    public int maxEnemies = 5;    
    public float spawnInterval = 2f;

    [Header("Cài đặt Kích thước Quái")]
    [Tooltip("Kích thước của quái khi xuất hiện (1 là giữ nguyên, 0.5 là thu nhỏ một nửa, 2 là gấp đôi)")]
    public float enemySize = 1f;      

    [Header("Vị trí Spawn")]
    public Transform[] spawnPoints;   

    private int currentSpawnedCount = 0;
    private float timer;

    void Update()
    {
       
        if (currentSpawnedCount < maxEnemies)
        {
            timer += Time.deltaTime;

            if (timer >= spawnInterval)
            {
                SpawnEnemy();
                timer = 0;
            }
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoints[randomIndex].position, spawnPoints[randomIndex].rotation);
        Vector3 spawnScale = newEnemy.transform.localScale;
        newEnemy.transform.localScale = new Vector3(enemySize, enemySize, spawnScale.z);

        currentSpawnedCount++; // Mỗi lần tạo ra 1 con thì cộng thêm 1 vào bộ đếm
        Debug.Log("Đã tạo: " + currentSpawnedCount + "/" + maxEnemies + " | Kích thước: " + enemySize);
    }
}