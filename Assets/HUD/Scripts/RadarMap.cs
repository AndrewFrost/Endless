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

        Debug.Log("Ship Count is " + Ship_Controls.active_Ships_List.Count);
        if (Ship_Controls.active_Ships_List.Count != 0)
        {
            for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
            {
                if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
                {
                    Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
                    playerPos = Ship_Controls.active_Ships_List[i].transform;
                }
                else
                {
                    Debug.Log("Generating 1 Enemy " + Ship_Controls.active_Ships_List[i].transform.position);
                    RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                }

            }
        }
    
    
    
    
    }
    public void UpdatePlayers()
    {

        Debug.Log("Ship Count is " + Ship_Controls.active_Ships_List.Count);
        if (Ship_Controls.active_Ships_List.Count != 0)
        {
            for (int i = 0; i < Ship_Controls.active_Ships_List.Count; i++)
            {

                
                if (Ship_Controls.active_Ships_List[i].player_Controlled == true)
                {
                    Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
                    playerPos = Ship_Controls.active_Ships_List[i].transform;
                }
                else
                {
                    Debug.Log("Generating 1 Enemy " + Ship_Controls.active_Ships_List[i].transform.position);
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
                        Debug.Log("Generating My Player at" + Ship_Controls.active_Ships_List[i].transform.position);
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
              
                        Vector3 radarPos = (playerPos.position - ro.owner.transform.position);
                        //angles between the main player vs enemies
                        float distToObject = Vector3.Distance(playerPos.position, ro.owner.transform.position) * mapScale;
                        float deltay = Mathf.Atan2(radarPos.x, radarPos.z) * Mathf.Rad2Deg - 270 - playerPos.eulerAngles.y;
                        radarPos.x = distToObject * Mathf.Cos(deltay * Mathf.Deg2Rad) * -1;
                        radarPos.z = distToObject * Mathf.Sin(deltay * Mathf.Deg2Rad);
                        //grabs the icon of main player and make child of panel
                        ro.icon.transform.SetParent(this.transform);
                        //set position of x and y
                        ro.icon.transform.position = new Vector3(radarPos.x, radarPos.z, 0) + this.transform.position;

                    }
                }



            
        
    
    
    
    
    
    
    }
  

    void OnDestroy()
    {
        
        RadarMap.RemoveRadarObject(this.gameObject);

    }



}
