using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GenerateRadarObject : MonoBehaviour {

    //public Image image;
    public Image EnemyImage;

	// Use this for initialization
	//void Start () 
   // {

      //  RadarMap.RegisterRadarObject(this.gameObject, EnemyImage);
	
	//}
	
	// Update is called once per frame
	void Update () 
    {
	

	}

    void OnDestroy()
    {

        RadarMap.RemoveRadarObject(this.gameObject);
    
    }
}
