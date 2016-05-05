using UnityEngine;
using System.Collections;

public class Blackhole : MonoBehaviour {

    void OnTriggerEnter2D ( Collider2D other )
    {
        other.gameObject.GetComponentInParent<Rigidbody2D>().drag = 0.5f;
        //other.gameObject.transform.parent.transform.localScale = Vector3.Lerp(other.gameObject.transform.parent.transform.localScale - new Vector3 (0.7f,0.7f,0), other.gameObject.transform.parent.transform.localScale, 2.0f);


        //other.gameObject.GetComponentInParent<Health_Statistics>().hull_Integrity = -1f;
        //Destroy(other.gameObject.GetComponentInParent, 2);
    }

    void OnTriggerStay2D (Collider2D other)
    {
        //disable the players ship control while in black hole
        if (other.gameObject.GetComponentInParent<Ship_Controls>() != null)
        {
            other.gameObject.GetComponentInParent<Ship_Controls>().enabled = false;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        //enable the players ship control when exiting the black hole
        if (other.gameObject.GetComponentInParent<Ship_Controls>() != null)
        {
            other.gameObject.GetComponentInParent<Ship_Controls>().enabled = true;
        }
    }
}
