using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.RewardStamina();

               
                GameManager.instance.TriggerCameraShake(0.1f, 0.05f);
            }

            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlayTapClip();
            }

            Destroy(gameObject);
        }
    }
}