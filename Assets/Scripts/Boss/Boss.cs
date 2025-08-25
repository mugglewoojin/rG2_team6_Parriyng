using UnityEngine;

public class Boss : MonoBehaviour
{
    public GameObject HT;
    void Start(){
        Instantiate(HT, new Vector3(0, 0, 0), Quaternion.identity);
    }
}
