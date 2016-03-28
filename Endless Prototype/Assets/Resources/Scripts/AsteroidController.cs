using UnityEngine;
using System.Collections;

public class AsteroidController : MonoBehaviour {

    float speed;  //for asteroid speed

	// Use this for initialization
	void Start () {
        speed = 2f; //set speed
	}
	
	// Update is called once per frame
	void Update () {
        //get the asteroid position
        Vector2 position = transform.position;

        //compute the asteroid position
        position = new Vector2(position.x - speed * Time.deltaTime, position.y);

        //update asteroid position
        transform.position = position;

        //this is the bottom-left point of the screen
        Vector2 min = new Vector2(-20, 0);

        //if the asteroid goes outside the map then destroy it
        if(transform.position.x < min.x)
        {
            Destroy(gameObject);
        }
	}
}
