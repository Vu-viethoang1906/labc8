using UnityEngine;

public class AutoEnemySpawner : MonoBehaviour
{
    // Mảng chứa các loại quái (Kéo EnemyFast và EnemyStrong vào đây)
    public GameObject[] enemyPrefabs;

    // Thời gian chờ giữa mỗi lần sinh quái (ví dụ: 2 giây)
    public float spawnInterval = 2f;

    // Bộ đếm thời gian
    private float timer = 0f;

    void Update()
    {
        // Cộng dồn thời gian thực tế vào bộ đếm
        timer += Time.deltaTime;

        // Nếu thời gian chờ đã đủ
        if (timer >= spawnInterval)
        {
            SpawnRandomEnemy(); // Gọi hàm sinh quái
            timer = 0f;         // Reset đồng hồ về 0 để đếm lại
        }
    }

    void SpawnRandomEnemy()
    {
        // Kiểm tra an toàn: Nếu quên chưa bỏ quái vào mảng thì không làm gì cả
        if (enemyPrefabs.Length == 0) return;

        // Chọn ngẫu nhiên một con số từ 0 đến số lượng quái đang có trong mảng
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyToSpawn = enemyPrefabs[randomIndex];

        // Tạo một tọa độ lệch ngẫu nhiên (Offset) để quái không sinh ra đè khít lên nhau
        Vector3 randomOffset = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
        Vector3 spawnPosition = transform.position + randomOffset;

        // Triệu hồi quái vật
        Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);
    }
}