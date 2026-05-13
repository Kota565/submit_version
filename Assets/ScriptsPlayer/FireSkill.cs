using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class FireSkill : MonoBehaviour
{
    [SerializeField] private GameObject magicPrefab; //魔法のPrefab
    [SerializeField] private GameObject magicPrefab2; //魔法のPrefab2
    [SerializeField] private float magicSpeed = 10f; //魔法のスピード
    [SerializeField] private float magicSpeed2 = 10f; //魔法のスピード2
    [SerializeField] private float fireUp2 = 10f; //魔法の上方向の力の大きさ
    [SerializeField] private float magicIntervalTime = 0.5f; //魔法を打つことができるインターバル
    [SerializeField] private float magicIntervalTime2 = 0.5f; //魔法を打つことができるインターバル2
    [SerializeField] private float adjustPos_R = 1f; //右を向いているとき、プレイヤーより少し手前から魔法を打つ
    [SerializeField] private float adjustPos_L = -1f; //左を向いているとき、プレイヤーより少し手前から魔法を打つ
    [SerializeField] private float adjustPos_Lv2 = 1; //プレイヤーの少し上から生成するため

    private bool isInterval = false; //インターバル中はtrue
    private bool isInterval2 = false; //インターバル中はtrue
    private SpriteRenderer sr;
    private Animator animator;
    [SerializeField] private float animInterval = 0.15f; //アニメーションのインターバル
    [SerializeField] private float animInterval2 = 0.15f; //アニメーションのインターバル
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        ElementType element = ElemntChange.Instance.GetCurrentElement();
        //現在の属性が炎なら
        if(element == ElementType.Fire)
        {
            StartCoroutine(ShootButton());
        }
        //もしSキーを押すかつインターバル中でなければ
        if (Input.GetKeyDown(KeyCode.S) && isInterval == false)
        {
            SE_Manager.Instance.FireSE(); //炎魔法SEを鳴らす
            Shoot();
        }
    }
    

    void Shoot()
    {
        float adjustPos;
        Vector2 direction;
        //左を向いているときは
        if(sr.flipX)
        {
            adjustPos = adjustPos_L;
            direction = Vector2.left;
        }
        //右を向いているときは
        else
        {
            adjustPos = adjustPos_R;
            direction = Vector2.right;
        }
        Vector3 shootPos = transform.position; //発射位置はプレイヤーの座標
        shootPos.x += adjustPos; //プレイヤーより少し手前の座標を指定
        GameObject fire = Instantiate(magicPrefab, shootPos, Quaternion.identity); //魔法生成
        Rigidbody2D rb = fire.GetComponent<Rigidbody2D>(); //魔法を生成してからRigidBody２Dを取得する必要がある
        rb.AddForce(direction*magicSpeed, ForceMode2D.Impulse); //力を加える
        StartCoroutine(Interval());
    }
    void Shoot2()
    {
        Vector2 direction;
        //左を向いているときは
        if(sr.flipX == false)
        {
            direction = Vector2.right;
        }
        //右を向いているときは
        else
        {
            direction = Vector2.left;
        }
        Vector2 shootPos = transform.position; //発射位置はプレイヤーの座標
        shootPos.y += adjustPos_Lv2; //プレイヤーより少し上から魔法を打つ
        GameObject fire = Instantiate(magicPrefab2, shootPos, Quaternion.identity); //魔法生成
        Rigidbody2D rb = fire.GetComponent<Rigidbody2D>(); 
        rb.AddForce(direction*magicSpeed2, ForceMode2D.Impulse); //力を加える
        rb.AddForce(Vector2.up*fireUp2, ForceMode2D.Impulse); //瞬間に上向きの力を加える
        StartCoroutine(Interval2());
    }

    IEnumerator Interval()
    {
        
        isInterval = true;
        yield return new WaitForSeconds(magicIntervalTime); //インターバル時間
        isInterval = false;
    }
     IEnumerator Interval2()
    {
        isInterval2 = true;
        yield return new WaitForSeconds(magicIntervalTime2); 
        isInterval2 = false;
    }
    IEnumerator ShootButton()
    {
        //左クリックを押すかつインターバル中でなければ
        if (Input.GetMouseButtonDown(0) && isInterval == false)
        {
            SE_Manager.Instance.FireSE();
            animator.SetBool("Skill",true);
            Shoot();
            yield return new WaitForSeconds(animInterval);
            animator.SetBool("Skill",false);
        }
        //右クリックを押すかつインターバル中でなければ
        if (Input.GetMouseButtonDown(1) && isInterval2 == false)
        {
            SE_Manager.Instance.FireSE();
            animator.SetBool("Skill",true);
            Shoot2();
            yield return new WaitForSeconds(animInterval2);
            animator.SetBool("Skill",false);
        }
    }
}

