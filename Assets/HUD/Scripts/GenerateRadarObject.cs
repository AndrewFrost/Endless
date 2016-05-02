using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GenerateRadarObject : MonoBehaviour {

    //public Image image;
    public Image EnemyImage;
    private GameObject MiniMap;
    private RadarMap radar_map;

    void Start()
    {
         MiniMap = GameObject.Find("MiniMap");
         this.radar_map = MiniMap.GetComponent<RadarMap>();
         this.radar_map.RegisterRadarObject(this.gameObject, this.radar_map.EnemyImage);
    
    }
	
    void OnDestroy()
    {

        RadarMap.RemoveRadarObject(this.gameObject);
    
    }
  
}
