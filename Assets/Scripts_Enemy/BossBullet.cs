using UnityEngine;

public class BossBullet : MonoBehaviour
{
    [SerializeField] private int attack = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player_HP player_HP = collision.GetComponent<Player_HP>();
            if (player_HP != null)
            {
                //ダメージを与える
                player_HP.PlayerHPDown(attack);
            }
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
    
}
