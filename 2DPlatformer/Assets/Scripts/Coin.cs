using UnityEngine;

public class Coin : MonoBehaviour
{
 private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.tag == "Player")
    {
        Player player = collision.gameObject.GetComponent<Player>();
        player.AddCoin(); // Gebruik de nieuwe methode
        Destroy(gameObject);
    }
  }
}
