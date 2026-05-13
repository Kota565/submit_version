using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MySceneManager : MonoBehaviour
{
    [SerializeField] private String bossScene;
    public void OnClickPlay()
    {
        SceneManager.LoadScene("SampleScene");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player_HP.Instance.LoadHP();
            Player.Instance.Loadlevels();
            SceneManager.LoadScene(bossScene);
        }
    }
}
