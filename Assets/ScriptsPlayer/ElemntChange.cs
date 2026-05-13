using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public enum ElementType
{
    Fire,
    Ice
}
public class ElemntChange : MonoBehaviour
{
    public static ElemntChange Instance {get; private set;}
    //リストを利用する　インスペクター上でアイコンをタッチする
    //変数の型をGameObjectにしているのはSetActiveを使うため
    [Header("アイコンUI(順番通りに割り当てる)")]
    [SerializeField] private List<GameObject> elementIcons;

    private int currentIndex = 0; //現在のインデックス

    private List<ElementType> elementList = new List<ElementType>
    {
        ElementType.Fire,
        ElementType.Ice
    };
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
        if (elementIcons.Count != elementList.Count)
        {
            Debug.LogWarning("アイコンの数と属性が一致しません");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwitchElement();
    }

    // Update is called once per frame
    void Update()
    {
        Mousewheel();
    }

    private void Mousewheel()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel"); 
        if (scroll > 0f)
        {
            
            //+1して要素数で割った余り(%)をとることで[末尾から先頭へループ]させる
            currentIndex = (currentIndex + 1) % elementList.Count; //属性が2種類→elementList.Countは2
            SwitchElement();
        }
        if (scroll < 0f)
        {
            //-1してそのまま%をとると負の値になる可能性があるので、要素数(elementList.Count) を足してから%をとっている
            currentIndex = (currentIndex - 1 + elementList.Count) % elementList.Count; 
            SwitchElement();
        }
    }
    private void SwitchElement ()
    {
        //Debug.Log("属性切り替え:" + elementList[currentIndex]); //デバッグ用
        //このfor文でリストを全部しらべて、今のインデックスに一致するアイコンだけActiveにする
        for (int i = 0;i<elementIcons.Count;i++)
        {
            elementIcons[i].SetActive(i==currentIndex);
        }
    }
    public ElementType GetCurrentElement()
    {
        return elementList[currentIndex]; //現在のインデックスを渡して技を打てるかどうか調べることができる
    }
}
