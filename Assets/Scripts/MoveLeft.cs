using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    void Update()
    {
        // Nếu GameManager đang chơi thì di chuyển đối tượng sang trái dựa theo gameSpeed
        if (GameManager.instance != null)
        {
            transform.Translate(Vector3.left * GameManager.instance.gameSpeed * Time.deltaTime);
        }
    }
}