
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Enemy_HP : MonoBehaviour
{
    private int nowEnemyHP; //現在のHP
    public int addScore = 1; //敵を倒したときに足されるスコア
    [SerializeField] private int maxHP = 5; //最大HP
    [SerializeField] private int exp = 5; //敵の経験値
    [SerializeField] private Image hpBar; //HPバー
    [SerializeField] float invincibleTime = 0.5f; //無敵時間
    [SerializeField] float blinkInterval = 0.1f; //点滅間隔
    private SpriteRenderer sr;
    private bool isInvincible = false; // 無敵の時にtrue

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        nowEnemyHP = maxHP; //はじめにHPを満タンにする
        nowEnemyHP = Mathf.Clamp(nowEnemyHP,0,maxHP); 
        UpdateHPBar(); //HPバーの更新
    }
    /// <summary>
    /// Magicクラスなどで呼び出す
    /// </summary>
    /// <param name="playerATK"></param>
    public void EnemyHPDown(int playerATK)
    {
        if (isInvincible == false)
        {
        nowEnemyHP -= playerATK; //プレイヤーの攻撃力の分だけHPを減らす
        DamageTextSpawn.Instance.SpawnDamageTextEnemy(transform.position, playerATK);
        UpdateHPBar(); //HPバーの更新
        StartCoroutine(InvincibilityEnemy());
        //HPが0以下になれば
        if (nowEnemyHP <= 0)
        {
            Score_Manager.Instance.AddScore(addScore);
            Player.Instance.AddExp(exp);
            Destroy(gameObject); //敵を消滅
        }
        }
    }
    private IEnumerator InvincibilityEnemy()
    {
        isInvincible =  true;
        gameObject.layer = LayerMask.NameToLayer("DamageEnemy");
        float timer = 0f; //カウントアップタイマー
        while (timer < invincibleTime)
        {
            sr.enabled = !sr.enabled; //現在の透明度と入れ替え
            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval; //タイマー加算
        }
        sr.enabled = true; //最後は必ず透明にならないように
        gameObject.layer = LayerMask.NameToLayer("Enemy");
        isInvincible = false;
    }
    private void UpdateHPBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = (float) nowEnemyHP/maxHP; 
        }
    }
}
