using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    [Header("自分自身(ダメージテキスト)をアタッチ")]
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float lifeTime = 1f; //消えるまでの時間

    /// <summary>
    /// ダメージテキストの数字と位置を調整
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="startPosition"></param>
    public void Setup(int atk, Vector3 startPosition)
    {
        if (damageText != null)
        {
            damageText.text = atk.ToString(); //ダメージ量を代入
        }
        //開始位置を設定
        transform.position = startPosition;
        Destroy(gameObject, lifeTime);
    }
}
