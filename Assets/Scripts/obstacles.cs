using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private float moveSpeed;

    void Start()
    {
        // Khởi tạo nếu cần
    }

    void Update()
    {
        // Lấy tốc độ từ GameManager để di chuyển sang trái
        moveSpeed = GameManager.instance.GetGameSpeed();
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }

    // ĐOẠN TRONG CLIP ĐÂY KHANH: Bắt va chạm ngay trên vật cản
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu vật cản đụng trúng đối tượng có Tag là "Player"
        if (collision.CompareTag("Player"))
        {
            // Gọi hàm GameOver bên GameManager để dừng cuộc chơi
            GameManager.instance.GameOver();
        }
    }
}