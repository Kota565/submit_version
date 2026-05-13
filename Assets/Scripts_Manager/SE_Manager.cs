using Unity.VisualScripting;
using UnityEngine;

public class SE_Manager : MonoBehaviour
{
    [SerializeField] private AudioSource source_damage;//ダメージSEのAudiosource
    [SerializeField] private AudioClip clip_damage;//ダメージSEのAudioclip
    [SerializeField] private AudioSource source_Fire;//魔法SEのAudiosource
    [SerializeField] private AudioClip clip_Fire;//魔法SEのAudioclip
    [SerializeField] private AudioSource source_Ice;//魔法SEのAudiosource
    [SerializeField] private AudioClip clip_Ice;//魔法SEのAudioclip
    public static SE_Manager Instance {get; private set;} 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this; 
        }
        else
        {
            Destroy(gameObject); 
        }
        source_damage.clip = clip_damage;
        source_Fire.clip = clip_Fire;
    }
    
    public void DamageSE()
    {
        source_damage.Play();
    }
    public void FireSE()
    {
        source_Fire.Play();
    }
    public void IceSE()
    {
        source_Ice.Play();
    }

    
}
