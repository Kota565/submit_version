using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [Header("弾のPrefab")]
    [SerializeField] GameObject bossBullet;
    [Header("弾のスピード")]
    [SerializeField] float bulletSpeedX;
    [SerializeField] float bulletSpeedY;
    [Header("弾を出す位置を調整")]
    [SerializeField] float adjustPosX = 1f;
    [SerializeField] float adjustPosY = 1f;
    [Header("攻撃間隔")]
    [SerializeField] float IntervalTime = 0.5f;
    private bool canAttack = true;
    // Update is called once per frame
    void Update()
    {
        if (canAttack)
        {
            Shoot();
        }
    }
    void Shoot()
    {
        //連続攻撃できないようにする
        canAttack = false;
        int random = Random.Range(0,2);
        //弾を飛ばす方向
        Vector2 direction;
        //弾を出す位置
        Vector2 shootPos;
        if (random == 0)
        {
            direction = Vector2.right;
            //弾をうつ位置はボスの座標+調整分
            shootPos = new Vector2(transform.position.x + adjustPosX, transform.position.y + adjustPosY);
        }
        else
        {
            direction = Vector2.left;
            //弾をうつ位置はボスの座標+調整分
            shootPos = new Vector2(transform.position.x - adjustPosX, transform.position.y + adjustPosY);
        }
        //弾を生成
        GameObject bullet = Instantiate(bossBullet, shootPos,Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        //弾に力を加える　右上または左上
        rb.AddForce(direction * bulletSpeedX,ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * bulletSpeedY,ForceMode2D.Impulse);    

        StartCoroutine(AttackInterval());
    }

    IEnumerator AttackInterval()
    {
        //攻撃のインターバル分待機
        yield return new WaitForSeconds(IntervalTime);
        //攻撃可能にする
        canAttack = true;
    }

}
