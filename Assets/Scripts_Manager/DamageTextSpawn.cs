using UnityEngine;
using TMPro;
public class DamageTextSpawn : MonoBehaviour
{
    [Header("敵にダメージを与えたとき用のテキストPrefab")]
    [SerializeField] private TextMeshProUGUI damageTextPrefabEnemy;
    [Header("プレイヤーがダメージを受けたとき用のテキストPrefab")]
    [SerializeField] private TextMeshProUGUI damageTextPrefabPlayer;
    [Header("メインキャンバスにアタッチ")]
    [SerializeField] private Canvas mainCanvas;

    public static DamageTextSpawn Instance {get; private set;}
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
    /// <summary>
    /// ダメージテキストを生成する
    /// </summary>
    /// <param name="prefab"></param>
    /// <param name="WorldPosition"></param>
    /// <param name="atk"></param>
    private void SpawnDamageText(TextMeshProUGUI prefab, Vector3 WorldPosition, int atk)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(WorldPosition); 
        //生成するオブジェクトと親オブジェクト
        TextMeshProUGUI damageText = Instantiate(prefab, mainCanvas.transform); //テキストの生成

        DamageText text = damageText.GetComponent<DamageText>(); //DamageTextコンポーネントを取得
        //Textがnullでなければ(テキストprefabにDamageTextスクリプトがアタッチされていれば)
        if (text != null)
        {
            text.Setup(atk,screenPos); //DamageTextクラスでダメージと位置を調整
        }
        else
        {
            Debug.LogWarning("DamageTextがアタッチされていません",prefab);
        }
    }
    //Enemy_HPで呼び出す
    public void SpawnDamageTextEnemy(Vector3 worldPosition, int atk)
    {
        SpawnDamageText(damageTextPrefabEnemy, worldPosition, atk);
    }
    //Player_HPで呼び出す
    public void SpawnDamageTextPlayer(Vector3 worldPosition, int atk)
    {
        SpawnDamageText(damageTextPrefabPlayer, worldPosition, atk);
    }
}
