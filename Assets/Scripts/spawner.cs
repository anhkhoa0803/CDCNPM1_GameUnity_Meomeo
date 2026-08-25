using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform highPos;
    [SerializeField] private Transform lowPos;
    private float timer = 0;
    [SerializeField] private float spawnRate = 2f;

    // --- THÊM BIẾN QUẢN LÝ ĐỒNG XU ---
    [Header("--- CẤU HÌNH ĐỒNG XU ---")]
    [SerializeField] private GameObject coinPrefab;         // Kéo thả Prefab Coin vào đây
    [SerializeField] private float coinYOffset = 1.8f;      // Khoảng cách đồng xu bay phía trên vật cản
    [Range(0f, 1f)][SerializeField] private float coinSpawnChance = 0.3f; // Tỷ lệ xuất hiện (0.3 = 30%)
    // ---------------------------------

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    private void SpawnObstacle()
    {
        int index = Random.Range(0, obstacles.Length);
        GameObject spawnedObstacle = null; // Biến tạm để hứng vật thể vừa sinh ra

        if (index == 0 || index == 1)
        {
            spawnedObstacle = Instantiate(obstacles[index], lowPos.position, Quaternion.identity);
        }
        else if (index == 2)
        {
            spawnedObstacle = Instantiate(obstacles[index], highPos.position, Quaternion.identity);
        }

        // THUẬT TOÁN SINH ĐỒNG XU TRÊN ĐẦU VẬT CẢN VỪA TẠO
        if (spawnedObstacle != null && coinPrefab != null)
        {
            // Tung xúc xắc ngẫu nhiên từ 0.0 đến 1.0. Nếu nhỏ hơn hoặc bằng 0.3 thì trúng thưởng.
            if (Random.value <= coinSpawnChance)
            {
                // Lấy tọa độ của vật cản vừa tạo, cộng thêm một khoảng Y để đồng xu bay lên cao
                Vector3 coinPos = spawnedObstacle.transform.position + new Vector3(0, coinYOffset, 0);

                // Sinh ra đồng xu tại vị trí đã tính toán
                Instantiate(coinPrefab, coinPos, Quaternion.identity);
            }
        }
    }
}