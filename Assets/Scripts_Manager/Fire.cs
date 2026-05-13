using Unity.VisualScripting;
using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] private int playerATK = 1;
    [Header("レベルごとの攻撃力補正 この値を掛け算する")]
    [SerializeField] private float levelScalingRate = 0.2f; //レベルごとの攻撃力補正　この値を掛け算する
    private float levelAttackMultiplier; //プレイヤーレベルを考慮した攻撃力の倍率
    private int finalATK; //最終的な攻撃力
    [SerializeField] private bool fire1 = false; //fire2は敵を貫通する、これをチェックして貫通しないようにする
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Enemy hitEnemy = other.gameObject.GetComponent<Enemy>(); 
            Enemy_HP enemy_HP = other.gameObject.GetComponent<Enemy_HP>(); 
            if (enemy_HP != null)
            {
                levelAttackMultiplier = 1 + (Player.Instance.player_Lv - 1) * levelScalingRate; //1+(プレイヤーレベル-1)*補正倍率
                finalATK = Mathf.RoundToInt(playerATK * levelAttackMultiplier + Player.Instance.player_Lv); //プレイヤーのデフォルト攻撃力*レベルを考慮した倍率+レベル
                enemy_HP.EnemyHPDown(finalATK); //敵のHPをプレイヤーの攻撃力の分だけ減らすメソッドへ
                //Debug.Log(finalATK); //最終的な攻撃力を確認したいならこれを書く
            }
            SE_Manager.Instance.DamageSE();
            //Destroy(collision.gameObject); 
        }
        if (fire1 == true)
        {
            Destroy(gameObject); //何かにぶつかった時点で自身は消滅する
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject); 
        }

        
    }
}
