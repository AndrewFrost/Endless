using UnityEngine;
using System.Collections;

public class GameController : MonoBehaviour {

    public GameObject asteroid;
    public Vector2 spawnValues;

    void Start ()
    {
        SpawnWaves();
    }
    
    void SpawnWaves ()
    {
        Vector2 spawnPosition = new Vector2(spawnValues.x, Random.Range(-spawnValues.y, spawnValues.y));
        Quaternion spawnRotation = Quaternion.identity;
        Instantiate(asteroid, spawnPosition, spawnRotation);
    }
}
