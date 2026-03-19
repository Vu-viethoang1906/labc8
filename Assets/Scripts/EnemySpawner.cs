using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Biến này sẽ tạo ra một ô trống trên Inspector để bạn thả cái khuôn (Prefab) vào
    public GameObject enemyPrefab;

    void Update()
    {
        // Kiểm tra xem người chơi có vừa bấm phím Space không
        if(Input.GetKeyDown(KeyCode.Space))
        {
            // Instantiate là lệnh triệu hồi. Nó cần 3 thông tin:
            // 1. Triệu hồi cái gì? (enemyPrefab)
            // 2. Ở đâu? (transform.position - ngay tại vị trí của cục Spawner này)
            // 3. Góc xoay thế nào? (Quaternion.identity - giữ nguyên góc xoay mặc định, không xoay)
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
    }
}