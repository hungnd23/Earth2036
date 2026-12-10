using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
// Observer: chỉ phát sự kiện, không cần biết GameManager hay AudioManager.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            Player player = GetComponent<Player>();
            player.TakeDamage(10f);
        }
        else if (collision.CompareTag("usb"))
        {
            GameEvents.RaiseUsbCollected();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Energy"))
        {
            Destroy(collision.gameObject);
            GameEvents.RaiseEnergyCollected();
        }
    }
}