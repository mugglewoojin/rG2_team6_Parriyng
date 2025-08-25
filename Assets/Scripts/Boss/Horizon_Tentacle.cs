using UnityEngine;

public class Horizon_Tentacle : MonoBehaviour
{
    Collider2D coll;

    void Awake(){
        coll = GetComponent<Collider2D>();
    }
}
