using UnityEngine;
using System.Collections;

public class Blackhole : MonoBehaviour {

    public GameObject target;
    public float force;

    void OnTriggerStay2D ( Collider2D other )
    {
        //disables player control while in black hole
        //(GetComponent("Ship_Controls") as MonoBehaviour).enabled = false;

        this.gameObject.GetComponent<Rigidbody2D>().drag = 0.5f;
        transform.localScale -= new Vector3(0.7f, 0.7f, 0);
        
        Destroy(gameObject, 2);
    }
}
