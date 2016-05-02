using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GenerateRadarObject : MonoBehaviour {

    //public Image image;
    public Image EnemyImage;


    void Start()
    {

      
    
    }
	
	void Update () 
    {
	

	}

    void OnDestroy()
    {

        RadarMap.RemoveRadarObject(this.gameObject);
    
    }
  
}
