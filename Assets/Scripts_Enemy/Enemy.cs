using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f; //敵の移動速
    [SerializeField] private int enemyATK = 1; //敵の攻撃力
    
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        EnemyMove();
    }
    void EnemyMove()
    {
        //プレイヤーとは逆方向に移動することに注意
        float moveX;
        //反転していないときは
        if (sr.flipX == false)
        {
            moveX = -moveSpeed * Time.deltaTime;
        }
        //反転しているときは
        else
        {
            moveX = moveSpeed * Time.deltaTime;
        }
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    }
   
    private void OnTriggerEnter2D(Collider2D other)
    {
        //タグがTurnのオブジェクトにあたったら
        if (other.gameObject.CompareTag("Turn"))
        {
            //左右反転する
            sr.flipX = !sr.flipX;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //プレイヤーに当たったら
        if (collision.gameObject.CompareTag("Player"))
        {
            Player_HP.Instance.PlayerHPDown(enemyATK); //プレイヤーのHPを減らすメソッドへ
        }
    }
}
