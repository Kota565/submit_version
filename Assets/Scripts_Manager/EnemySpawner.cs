using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //カメラにはあたり判定(Triggerにチェックする必要がある)はもちろん、RigidBody2Dも必要である
    //このスクリプトは空のオブジェクトにアタッチ、空のオブジェクトの座標に敵が生成される。空のオブジェクトにも当たり判定(Trigger)を付与

    [SerializeField] private GameObject enemyPrefab; //インスタンス化する敵プレハブ
    private GameObject enemy; //敵がNULLのときに生成するために変数を用意する

    [SerializeField] private int spawnLimit = 3; //生成の回数制限
    private int spawnCount = 0; //スポーン回数

    [SerializeField] private float spawnIntervalTime = 60f; //インターバル時間
    [SerializeField] private bool isInterval = false; //１度生成するとtrueになる

    void OnTriggerEnter2D(Collider2D other)
    {
        //インターバル中じゃないかつカウントがまだ上限に達していないかつタグがMainCameraのオブジェクトにふれたら
        if (isInterval == false && spawnCount < spawnLimit && other.CompareTag("MainCamera"))
        {
            //敵がNULLならば(敵が重複することはない)
            if (enemy == null)
            {
                spawnCount++; //カウントを+1
                if (enemyPrefab != null)
                {
                enemy = Instantiate(enemyPrefab,transform.position,Quaternion.identity); //敵を生成
                }
                StartCoroutine(Interval()); //インターバル
            }
        }
    }

    IEnumerator Interval()
    {
        isInterval = true;
        yield return new WaitForSeconds(spawnIntervalTime);
        isInterval = false;
    }
}
