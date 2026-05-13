using Unity.VisualScripting;
using UnityEngine;

public class Camera_Manager : MonoBehaviour
{
    [SerializeField] private Player player; //プレイヤーを代入
    [SerializeField] private float x_min; //カメラのｘ座標の最小値を代入
    [SerializeField] private float x_max; //カメラのｘ座標の最大値を代入
    [SerializeField] private float y_min; //カメラのｙ座標の最小値を代入
    [SerializeField] private float y_max; //カメラのｙ座標の最大値を代入
    
    // Update is called once per frame
    void Update()
    {
        PlayerTrace();
    }

    void PlayerTrace()
    {
        if (player != null)
        {
            float x = player.transform.position.x; //xにプレイヤーのx座標を代入
            float y = player.transform.position.y; //yにプレイヤーのy座標を代入
            x = Mathf.Clamp(x, x_min, x_max); 
            y = Mathf.Clamp(y, y_min, y_max);
            transform.position = new Vector3(x, y, transform.position.z); //カメラの座標をプレイヤーの座標に合わせる
        }
    }
}
