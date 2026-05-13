using UnityEngine;

public class BackGround : MonoBehaviour
{
    private float startPosX; //背景の最初の位置
    private float backGroundWidthX; //画像の横幅を代入する変数
    [Header("遠くにある背景ほどこの値を大きくする")]
    [SerializeField, Range(0,1)] private float parallaxEffect = 1f;
    [SerializeField] private GameObject maincamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosX = transform.position.x;
        backGroundWidthX = GetComponent<SpriteRenderer>().bounds.size.x; //画像の横幅を代入する
    }
    /// <summary>
    /// 背景ががたがたしないようにLateUpdateを使用
    /// </summary>
    // Update is called once per frame
    void LateUpdate()
    {
        ParallaxX();
    }

    private void ParallaxX()
    {
        float repositionCheckX = maincamera.transform.position.x * (1 - parallaxEffect); //背景が1枚分ずれたかどうかを判断する基準値
        float backGroundMoveX = maincamera.transform.position.x * parallaxEffect; //カメラに対して背景がどれだけ動くか

        float newX = Mathf.Round((startPosX + backGroundMoveX) * 100f)/100f; //少数第２位まで四捨五入してガタガタ防止
        transform.position = new Vector3(newX,transform.position.y,transform.position.z); //座標更新

        if(repositionCheckX > startPosX + backGroundWidthX) //カメラから背景１枚分ズレたら
        {
            startPosX += backGroundWidthX; //背景を再配置
        }
        else if(repositionCheckX < startPosX - backGroundWidthX)
        {
            startPosX -= backGroundWidthX;
        }
    }
}
