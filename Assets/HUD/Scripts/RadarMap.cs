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
    private bool dead;

    //increase decrease the distance between objects in radar
    //float mapScale = 0.100f;
    float mapScale = 0.150f;

    public static List<RadarObject> radObjects = new List<RadarObject>();
    
    //public Ship_Controls scriptControls;

    // Use this for initialization
    void Start()
    {
        dead = false;
        //StartCoroutine(GrabPlayers());
        //InvokeRepeating("UpdateRemove", 3, 1.0f);
        
    }


    IEnumerator GrabPlayers()
    {
        yield return new WaitForSeconds(4.0f);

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
                    //Ship_Controls.active_Ships_List[i].gameObject.AddComponent<GenerateRadarObject>();
                    RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                    Debug.Log("Object Name " + Ship_Controls.active_Ships_List[i].gameObject.name);
                }

            }
        }
    
    
    
    
    }


    public void CheckMyPosition()
    {
        for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
        {
            if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
            {  
                playerPos = Ship_Controls.active_Ships_List[i].transform;
            }

        }

    }
    public void CheckShipArray()
    {
        Debug.Log("Radar Objects Count " + radObjects.Count);
        Debug.Log("Ship Count " + Ship_Controls.active_Ships_List.Count);

        
            for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
            {


                if (radObjects.Count == 0 || radObjects.Count < Ship_Controls.active_Ships_List.Count)
                {
                    if (Ship_Controls.active_Ships_List[i].player_Controlled == false)
                    {
                        if (radObjects.Count == 0)
                        {
                            Debug.Log("Added Ship Radar---------------");
                            RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                            Debug.Log("Object Name " + Ship_Controls.active_Ships_List[i].gameObject);
                        }
                        //else
                        // {
                        //for (int z = 0; z < radObjects.Count; z++)
                        //  {
                        // if (Ship_Controls.active_Ships_List[i].gameObject != radObjects[z].owner.gameObject)
                        //  {
                        //  Debug.Log("Added Ship Radar---------------");
                        ////   RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                        //  Debug.Log("Object Name " + Ship_Controls.active_Ships_List[i].gameObject.name);
                        //  }
                        // }

                        // }
                        // }
                    }
                }
              
                
        
            }
        


    }
   

    // Update is called once per frame
    void Update()
    {
       
       Debug.Log("Radar Objects Count " + radObjects.Count);
       Debug.Log("Ship Count " + Ship_Controls.active_Ships_List.Count);
       CheckMyPosition();
       // if(playerPos != null)
        //{
            //CheckShipArray();
        //}
       CheckNulls();
       DrawRadarDots();

    }


    //should run on the player not as the user being controlled
    //prefab coming accross
    //adds radarobject to list
    public void RegisterRadarObject(GameObject o, Image i)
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
                Debug.Log("Removed Blip");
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
    public void CheckNulls()
    {

        foreach (RadarObject ro in radObjects)
        {
            if (ro.owner == null)
            {
                Debug.Log("RO IS BEING DELETED!");
                RemoveRadarObject(ro.owner.gameObject);
            }
            else
            {
                ///Debug.Log("Postion of RO " + ro.owner.transform.position);
            }
        }

    }

    public void DrawRadarDots()
    {

        if (playerPos == null)
        {
            Debug.Log("Position Not Set Yet");

        }
        else
        {
            foreach (RadarObject ro in radObjects)
            {

                 //gets owner position determines its position vs main player
                
                ro.icon.transform.SetParent(this.transform);
                if (ro.owner != null)
                {
                    ro.icon.transform.localPosition = (ro.owner.transform.position - playerPos.position) * mapScale;
                }

            }
        }




       }

  

 

}
