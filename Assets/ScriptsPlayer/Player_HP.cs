using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player_HP : MonoBehaviour
{
    private int nowPlayerHP; //現在のHP
    [SerializeField] private int maxHP = 5; //最大HP
    [SerializeField] private TextMeshProUGUI hpText; //HPテキスト
    [SerializeField] private Image hpBar; //HPのバー
    [SerializeField] float invincibleTime = 0.5f; //無敵時間
    [SerializeField] float blinkInterval = 0.1f; //点滅間隔
    private SpriteRenderer sr;
    private bool isInvincible = false; // 無敵の時にtrue
    public static Player_HP Instance { get; private set;}
    private void Awake()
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
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        
        if (PlayerPrefs.HasKey("PlayerHP"))
        {
            LoadHP();
        }
        else
        {
            maxHP += (Player.Instance.player_Lv - 1) * Player.Instance.plusHP; //(現在のレベル-1)×レベルアップしたときのHPの増加量
            nowPlayerHP = Mathf.Clamp(nowPlayerHP,0,maxHP); 
            nowPlayerHP = maxHP; //はじめにHPを満タンにする

            SaveHP();
        }
        
        UpdateHPText(); //HPテキスト更新
        UpdateHPBar(); //HPバーの更新
        
    }
    void Update()
    {
        ResetHP();
    }
    //レベルアップしたときに呼ばれる
    public void LvUpHP(int plusHP)
    {
        maxHP += plusHP; //最大HPの更新
        SaveHP();
        Heal(999); //全回復
        
    }
    //回復　レベルアップのときにも呼ばれる
    public void Heal(int healAmount)
    {
        nowPlayerHP += healAmount; //回復
        SaveHP();
        nowPlayerHP = Mathf.Clamp(nowPlayerHP,0,maxHP); // 最大値の更新
        UpdateHPBar();
        UpdateHPText();
    }
    /// <summary>
    /// Enemyクラスで呼び出す
    /// </summary>
    /// <param name="enemyATK"></param>
    public void PlayerHPDown(int enemyATK)
    {
        //無敵でなければ
        if (isInvincible == false)
        {
        nowPlayerHP -= enemyATK; //敵の攻撃力の分だけHPを減らす
        SaveHP();
        DamageTextSpawn.Instance.SpawnDamageTextPlayer(transform.position, enemyATK);
        UpdateHPText(); //HPテキストの更新
        UpdateHPBar(); //HPバーの更新
        StartCoroutine(InvincibilityPlayer()); //無敵点滅
        //HPが0以下になれば
        if (nowPlayerHP <= 0)
        {
            Player.Instance.LvUpHPReset();
            Reset();
            SceneManager.LoadScene("TitleScene"); //タイトルに移動
        }
        }
    }
    //無敵　点滅
    private IEnumerator InvincibilityPlayer()
    {
        isInvincible =  true;
        gameObject.layer = LayerMask.NameToLayer("DamagePlayer");
        float timer = 0f; //カウントアップタイマー
        while (timer < invincibleTime)
        {
            sr.enabled = !sr.enabled; //現在の透明度と入れ替え
            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval; //タイマー加算
        }
        sr.enabled = true; //最後は必ず透明にならないように
        gameObject.layer = LayerMask.NameToLayer("Player");
        isInvincible = false;
    }
    private void UpdateHPText()
    {
        if (hpText != null)
        {
            hpText.text = nowPlayerHP.ToString(); //HPテキストの更新
        }
    }
    private void UpdateHPBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = (float)nowPlayerHP / maxHP; 
        }
    }
    private void SaveHP()
    {
        PlayerPrefs.SetInt("PlayerHP",nowPlayerHP);
        PlayerPrefs.SetInt("PlayerMaxHP",maxHP);
        PlayerPrefs.Save();
    }
    public void LoadHP()
    {
        nowPlayerHP = PlayerPrefs.GetInt("PlayerHP",maxHP);
        maxHP = PlayerPrefs.GetInt("PlayerMaxHP",5);
    }
    private void ResetHP()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("HPReset");
            PlayerPrefs.DeleteKey("PlayerHP");
            PlayerPrefs.DeleteKey("PlayerMaxHP");
            PlayerPrefs.Save();
        }
    }
    public void Reset()
    {
        
        maxHP = 5;
        nowPlayerHP = 5;
        SaveHP();
        LoadHP();
    }

}

