using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
public class IceSkill : MonoBehaviour
{
    [SerializeField] private GameObject icePrefab; //魔法のPrefab
    [SerializeField] private GameObject icePrefab2; //魔法のPrefab2
    [SerializeField] private float iceSpeed = 10f; //魔法のスピード
    [SerializeField] private float iceIntervalTime = 0.5f; //魔法を打つことができるインターバル
    [SerializeField] private float iceIntervalTime2 = 0.5f; //魔法を打つことができるインターバル2
    [SerializeField] private float adjustPos_R = 1f; //右を向いているとき、プレイヤーより少し手前から魔法を打つ
    [SerializeField] private float adjustPos_L = -1f; //左を向いているとき、プレイヤーより少し手前から魔法を打つ
    [SerializeField] private float adjustPos2 = 5; //氷の生成場所とプレイヤーの距離
    [SerializeField] private float downMaxedistance = 5; //レイキャストの最大の長さ　地面から離れすぎると氷は生成されない
    [SerializeField] private float icePosAdjust_y = -0.5f; //氷がでる高さを調整する
    [SerializeField] private float ray_y  = 10f; //レイを高いところからだして、氷が地面に埋まらなくする
    [SerializeField] private LayerMask groundLayer; //地面のレイヤー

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
        //現在の属性が氷なら
        if(element == ElementType.Ice)
        {
            StartCoroutine(ShootButton());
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
        GameObject ice = Instantiate(icePrefab, shootPos, Quaternion.identity); //魔法生成
        Rigidbody2D rb = ice.GetComponent<Rigidbody2D>(); //魔法を生成してからRigidBody２Dを取得する必要がある
        rb.AddForce(direction*iceSpeed, ForceMode2D.Impulse); //力を加える
        StartCoroutine(Interval());
    }
    IEnumerator Shoot2()
    {
        Vector2 shootPos;
        //左を向いているときは
        if(sr.flipX == false)
        {
            shootPos = transform.position + transform.right * adjustPos2; //プレイヤーの座標＋右方向×調整の値
        }
        //右を向いているときは
        else
        {
            shootPos = transform.position - transform.right * adjustPos2; //プレイヤーの座標＋左方向×調整の値
        }
        shootPos.y += ray_y; //プレイヤーより上から魔法を打つ
        //Debug.DrawRay(shootPos, Vector2.down * downMaxedistance, Color.blue, 1f); //光線の可視化
        RaycastHit2D hit = Physics2D.Raycast(shootPos, Vector2.down, downMaxedistance,groundLayer); //shootPosから下方向へdownmaxdistanse分の長さの光線を出す
        //もし光線が地面に当たったら
        if (hit.collider != null)
        {
            Vector2 spawnPos = hit.point; //当たった座標をspawnposに代入
            float iceHeight = icePrefab2.GetComponent<SpriteRenderer>().bounds.size.y; //氷魔法のｙサイズを取得
            spawnPos.y += iceHeight / 2f + icePosAdjust_y; //氷の高さ分の調整
            Instantiate(icePrefab2,spawnPos,Quaternion.identity); //氷生成
            StartCoroutine(Interval2()); //インターバル
            //地面を検知できなくて氷を生成できないパターンがあるため、アニメーションやＳＥはshoot2に書いた
            SE_Manager.Instance.IceSE();
            animator.SetBool("Skill", true);
            yield return new WaitForSeconds(animInterval2);
            animator.SetBool("Skill", false);
        }
    }

    IEnumerator Interval()
    {
        isInterval = true;
        yield return new WaitForSeconds(iceIntervalTime); //インターバル時間
        isInterval = false;
    }
     IEnumerator Interval2()
    {
        isInterval2 = true;
        yield return new WaitForSeconds(iceIntervalTime2); 
        isInterval2 = false;
    }
    IEnumerator ShootButton()
    {
        //左クリックを押すかつインターバル中でなければ
        if (Input.GetMouseButtonDown(0) && isInterval == false)
        {
            SE_Manager.Instance.IceSE();
            animator.SetBool("Skill",true);
            Shoot();
            yield return new WaitForSeconds(animInterval);
            animator.SetBool("Skill",false);
        }
        //右クリックを押すかつインターバル中でなければ
        if (Input.GetMouseButtonDown(1) && isInterval2 == false)
        {
            StartCoroutine(Shoot2());
        }
    }
}

