using UnityEngine;
using System.Collections;

public class AsteroidSpawner : MonoBehaviour {

    public GameObject Asteroid;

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

    void SpawnAsteroid()
    {
        //Vector2 min = Camera.main.ViewportToWorldPoint ( new Vector2 (0, 0));
        Vector2 min = new Vector2(20, -10);
        //Vector2 max = Camera.main.ViewportToWorldPoint ( new Vector2 (1, 1));
        Vector2 max = new Vector2(20, 10);


        //instantiate asteroid
        GameObject anAsteroid = (GameObject)Instantiate(Asteroid);
        anAsteroid.transform.position = new Vector2(max.x, Random.Range(min.y, max.y));

        //when to spaen next asteroid
        spawnNextAsteroid();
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
