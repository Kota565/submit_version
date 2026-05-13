using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClearManager : MonoBehaviour
{
   [SerializeField] private GameObject boss;
   [SerializeField] private string clearscene;
   [SerializeField] private GameObject bgmboss;
   [SerializeField] private GameObject bgmClear;
   [Header("表")]
   [SerializeField] private GameObject Panel;
   [Header("裏")]
   [SerializeField] private GameObject Panel2;

    void Start()
    {
        bgmboss.SetActive(true);
        bgmClear.SetActive(false);
        Panel.SetActive(false);
        Panel2.SetActive(true);

    }
    void Update()
    {
        //ボスを倒したら
        if (boss == null)
        {
            //BGM切り替え
            bgmboss.SetActive(false);
            bgmClear.SetActive(true);
            //看板切り替え
            Panel.SetActive(true);
            Panel2.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (boss == null && collision.gameObject.CompareTag("Player"))
        {
            Player.Instance.LvUpHPReset();
            Player_HP.Instance.Reset();
            SceneManager.LoadScene(clearscene);
        }
    }
}
