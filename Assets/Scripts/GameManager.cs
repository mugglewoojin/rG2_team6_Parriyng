using UnityEngine;

public class GameManager : MonoBehaviour
{
    GameManager Instance;
    
    GameObject boss;
    GameObject player;

    [Header("# Player")]
    public float playerHP;
    public float playerATK;
    public float PP;  //parrying point

    public bool playerDie;

    [Header("# Boss")]
    public float bossHP;
    public float bossATK;
    public float bossHP2;  //phase2 hp

    public float bossCoolTime;
    public bool bossDie;

    [Header("# Others")]
    public float GameTime;


    void Awake(){
        Instance = this;
    }
}
