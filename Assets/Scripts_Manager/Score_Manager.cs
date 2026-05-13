using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
public class Score_Manager : MonoBehaviour
{
    [SerializeField] private Text scoreText; //UIを代入
    private int score = 0; //現在のスコア

    public static Score_Manager Instance {get; private set;} 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance == null)
        {
            Instance = this; 
        }
        else
        {
            Destroy(gameObject); 
        }
        scoreText.text = score.ToString();
    }
    //スコア加算
    public void AddScore(int value)
    {
        score += value;
        UpdateScoreText();
    }
    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }

}
