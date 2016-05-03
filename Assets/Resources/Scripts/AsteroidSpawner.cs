using UnityEngine;
using System.Collections;

public class AsteroidSpawner : MonoBehaviour {

    public GameObject Asteroid;
	public int maxSpawnCount;
    public float maxSpawnRateinSeconds = 10f;

	// Use this for initialization
	void Start () {
        Invoke("SpawnAsteroid", maxSpawnRateinSeconds);

        //increase spawn rate every 30 seconds
        InvokeRepeating("IncreaseSpawnRate", 0f, 30f);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public Vector2 location = new Vector2 (1500, 0);
	public Vector2 min = new Vector2(-1000, -1000);
	//Vector2 max = Camera.main.ViewportToWorldPoint ( new Vector2 (1, 1));
	public Vector2 max = new Vector2(1000, 1000);
    void SpawnAsteroid()
    {
        //Vector2 min = Camera.main.ViewportToWorldPoint ( new Vector2 (0, 0));
        


		//public void Translate(float x, float y, float z, Space relativeTo = Space.Self);
        
	
		//instantiate asteroid
		if(PhotonNetwork.isMasterClient == true)
		{
			GameObject anAsteroid = (GameObject)PhotonNetwork.Instantiate("prefab/" + Asteroid.name, new Vector2 (location.x + Random.Range (min.x, max.x), location.y + Random.Range (min.y, max.y)), Quaternion.identity, 0); //(Asteroid);
	//		anAsteroid.transform.position = new Vector2 (location.x + Random.Range (min.x, max.x), location.y + Random.Range (min.y, max.y));
			//anAsteroid.transform.Translate(Random.Range(min.x, max.x), Random.Range(min.y, max.y), 0, Space.Self);
			anAsteroid.GetComponent<Dynamic_Object> ().initial_Angular_Velocity = Random.Range (anAsteroid.GetComponent<AsteroidController> ().minimum_Angle, anAsteroid.GetComponent<AsteroidController> ().maximum_Angle);
			anAsteroid.GetComponent<Dynamic_Object> ().initial_Velocity.x = Random.Range (anAsteroid.GetComponent<AsteroidController> ().minspeed, anAsteroid.GetComponent<AsteroidController> ().maxspeed);

			//when to spaen next asteroid
			spawnNextAsteroid ();
		}

    }

    void spawnNextAsteroid()
    {
        float spawnInSeconds;

        if (maxSpawnRateinSeconds > 1f)
        {
            spawnInSeconds = Random.Range(1f, maxSpawnRateinSeconds);
        }
        else
            spawnInSeconds = 1f;

        Invoke("SpawnAsteroid", spawnInSeconds);
    }

    void IncreaseSpawnRate()
    {
        if (maxSpawnRateinSeconds > 1f)
            maxSpawnRateinSeconds--;

        if (maxSpawnRateinSeconds == 1f)
            CancelInvoke("IncreaseSpawnRate");
    }
}
