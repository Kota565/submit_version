
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    
    public int player_Lv = 1; //プレイヤーのLV
    [SerializeField] private TextMeshProUGUI levelText; //レベルを表示
    public int player_exp = 0; //プレイヤーの経験値　レベルアップの度に0になる
    [SerializeField] private Image expBarImage; //経験値のバー
    [Header("プレイヤーLvのm乗*n")]
    [SerializeField] private float exp_n = 5f; 
    [SerializeField] private float exp_m = 1.5f; 
    [Header("LvUpしたときのHP上昇量")]
    public int plusHP = 5; //Player_HPスクリプトで使用
    [SerializeField] private float moveSpeed = 5.0f; //歩く速さ
    [SerializeField] private float jumpForce = 5.0f; //ジャンプ力
    private int jumpCount = 0; //ジャンプしたら１増加し、地面につけば０
    [SerializeField] private int jumpLimit = 3; //連続ジャンプできる回数
    private Rigidbody2D rb; //Rigidbody2D型の変数
    private SpriteRenderer sr; //SpriteRenderer型の変数
    private Animator animator; //Animator型の変数
    private bool isGround = true; //地面に接触していればtrueになる
    [SerializeField] private Transform groundCheck; //足元の空のオブジェクトをアタッチ
    [SerializeField] private LayerMask groundLayer; //地面のレイヤー
    [SerializeField] private float checkRadus = 0.1f; //足元をチェックする範囲(半径)
    [SerializeField] private float resporn_x; //リスポーン地点のX座標
    [SerializeField] private float resporn_y; //リスポーン地点のY座標
    public static Player Instance {get; private set;}

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        sr = GetComponent<SpriteRenderer>(); 
        animator = GetComponent<Animator>();
        PlayerPrefs.GetInt("PlayerHP");
        Loadlevels(); //ゲーム開始時にセーブしておいたレベルと経験値のデータをロード
        UpdateLevelText();
        UpdateEXPBar();
    }

    // Update is called once per frame
    void Update()
    {
        Jump(); 
        ResetDate();//Lをクリックするとレベルと経験値をリセット
    }
    
    private void FixedUpdate()
    {
        Walk();
    }
    /// <summary>
    /// 歩行関数
    /// </summary>
    void Walk()
    {
        float direction = Input.GetAxisRaw("Horizontal"); 
        
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y); 

        if (direction > 0) //右に進むと
        {
            sr.flipX = false; //右を向く
        }
        else if (direction < 0) //左に進むと
        {
            sr.flipX = true; //左を向く
        }
        if (direction != 0) //移動していれば
        {
            animator.SetBool("Walk",true); //歩行アニメーションON
        }
        else 
        {
            animator.SetBool("Walk",false); //歩行アニメーションOFF
        }
    }
    /// <summary>
    /// ジャンプ関数
    /// </summary>
    void Jump()
    {
        if (isGround == true) //地面に着地すれば
        {
            jumpCount = 0; //連続ジャンプカウントをリセット
        }
        isGround = Physics2D.OverlapCircle(groundCheck.position, checkRadus, groundLayer); //プレイヤーの足元の空オブジェクトがgroundLayerを検知するとtrueを返す
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && jumpCount < jumpLimit - 1) //もしスペースキーまたはWキーを押すかつジャンプカウントの制限に達していないならば
        {
            jumpCount++; //ジャンプカウント+1
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); //ジャンプする
        }
    }
    

    private void OnCollisionStay2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Dead"))
        {
            //リスポーン地点に移動
            transform.position = new Vector3(resporn_x, resporn_y, transform.position.z);
        }
    }
    // 経験値を追加してレベルアップをチェック　(Enemy_HPクラスで敵のEXPを管理)
    public void AddExp(int gainedExp)
    {
        player_exp += gainedExp;
        SaveLevels();
        UpdateEXPBar();
        CheckLevelUp();
    }
    //レベルアップ処理
    private void CheckLevelUp()
    {
        //プレイヤーの経験値が現在のレベルと対応する必要経験値以上なら
        while (player_exp >= GetRequiredExp(player_Lv))
        {
            player_exp -= GetRequiredExp(player_Lv); // 必要経験値分引く
            player_Lv++; //レベルアップ
            Player_HP.Instance.LvUpHP(plusHP); //レベルアップによる最大HPの更新+回復メソッドへ
            SaveLevels();

            UpdateEXPBar(); //経験値バー更新のメソッドへ
            UpdateLevelText(); //レベルのテキスト更新メソッドへ
        }
    }
    //次に必要な経験値を返す
    private int GetRequiredExp(int level)
    {
        return Mathf.RoundToInt(exp_n * Mathf.Pow(level,exp_m));
    }
    //レベルのテキスト更新
    private void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = player_Lv.ToString();
        }
    }
    // 経験値バーの更新
    public void UpdateEXPBar()
    {
        if (expBarImage != null)
        {
            expBarImage.fillAmount = (float)player_exp / GetRequiredExp(player_Lv);
        }
    }
    /// <summary>
    /// 経験値とレベルをセーブ
    /// </summary>
    private void SaveLevels()
    {
        PlayerPrefs.SetInt("Player_EXP",player_exp);
        PlayerPrefs.SetInt("Player_Lv", player_Lv);

        PlayerPrefs.Save();
    }
    /// <summary>
    /// 経験値とレベルをロード
    /// </summary>
    public void Loadlevels()
    {
        player_exp = PlayerPrefs.GetInt("Player_EXP",0); 
        player_Lv = PlayerPrefs.GetInt("Player_Lv", 1); 
    /// <summary>
    /// デバッグ用でLをクリックするとレベルが１に経験値が０になる
    /// </summary>
    private void ResetDate()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            Debug.Log("PowerLvReset");
            player_exp = 0;
            player_Lv = 1;
            SaveLevels();
            Loadlevels();
        }
    }
    public void LvUpHPReset()
    {
        player_exp = 0;
        player_Lv = 1;
        SaveLevels();
        Loadlevels();
    }
}

