using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class RadarObject
{

    public Image icon { get; set; }
    public GameObject owner { get; set; }


}



public class RadarMap : MonoBehaviour 
{

    //center player
    public Transform playerPos;
    public Image EnemyImage;

    //increase decrease the distance between objects in radar
    //float mapScale = 0.100f;
    float mapScale = 0.150f;

    public static List<RadarObject> radObjects = new List<RadarObject>();
    
    //public Ship_Controls scriptControls;

    // Use this for initialization
    void Start()
    {

        StartCoroutine(GrabPlayers());
        //InvokeRepeating("UpdatePlayers", 3, 0.5f);
        
    }

    IEnumerator GrabPlayers()
    {
        yield return new WaitForSeconds(2.0f);

//        Debug.Log("Ship Count is " + Ship_Controls.active_Ships_List.Count);
        if (Ship_Controls.active_Ships_List.Count != 0)
        {
            for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
            {
                if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
                {
//                    Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
                    playerPos = Ship_Controls.active_Ships_List[i].transform;
                }
                else
                {
//                    Debug.Log("Generating 1 Enemy " + Ship_Controls.active_Ships_List[i].transform.position);
                    RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                }

            }
        }
    
    
    
    
    }
    public void UpdatePlayers()
    {

//        Debug.Log("Ship Count is " + Ship_Controls.active_Ships_List.Count);
        if (Ship_Controls.active_Ships_List.Count != 0)
        {
            for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
            {

                
                if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
                {
//                    Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
                    playerPos = Ship_Controls.active_Ships_List[i].transform;
                }
                else
                {
//                    Debug.Log("Generating 1 Enemy " + Ship_Controls.active_Ships_List[i].transform.position);
                    Ship_Controls.active_Ships_List[i].gameObject.AddComponent<GenerateRadarObject>();
                    RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                }

            }
        }




    }

    // Update is called once per frame
    void Update()
    {

       
        UpdatePlayers();
        DrawRadarDots();
        //UpdatePlayers();



    }


    //should run on the player not as the user being controlled
    //prefab coming accross
    //adds radarobject to list
    public static void RegisterRadarObject(GameObject o, Image i)
    {

        Image EnemyImage = Instantiate(i);
        radObjects.Add(new RadarObject() { owner = o, icon = EnemyImage });
    
    
    }


    public static void RemoveRadarObject(GameObject o)
    {

        List<RadarObject> newList = new List<RadarObject>();
        for (int i = 0; i < radObjects.Count; i++)
        {

            if (radObjects[i].owner == o)
            {
                //remove from radar display
                Destroy(radObjects[i].icon);
                continue;


            }
            else
            {
                newList.Add(radObjects[i]);
            }
        
        
        }
        
        radObjects.RemoveRange(0, radObjects.Count);
        radObjects.AddRange(newList);

            
    }

    void DrawRadarDots()
    {

        //assign playerpos
        if (playerPos == null)
        {
            if (Ship_Controls.active_Ships_List.Count != 0)
            {
                for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
                {
                    if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
                    {
//                        Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
                        playerPos = Ship_Controls.active_Ships_List[i].transform;
                    }
                }

            }
        }
        else
        {

            foreach (RadarObject ro in radObjects)
            {

               //gets owner position determines its position vs main player
              
                        ro.icon.transform.SetParent(this.transform);
						ro.icon.transform.localPosition = (ro.owner.transform.position - playerPos.position) * mapScale;

                    }
                }



            
        
    
    
    
    
    
    
    }
  

    void OnDestroy()
    {
        
        RadarMap.RemoveRadarObject(this.gameObject);

    }



}
