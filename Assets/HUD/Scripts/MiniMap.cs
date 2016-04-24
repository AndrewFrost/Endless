using UnityEngine;
using System.Collections;

public class MiniMap : MonoBehaviour {

    public Transform Target;
    float mapScale = 0.150f;

    public Vector2 TransformPosition(Vector3 position)
    {

        Vector3 offset = position - Target.position;
        Vector2 newPosition = new Vector2(offset.x, offset.z);
        newPosition *= mapScale;
        return newPosition;
    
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
                    Target = Ship_Controls.active_Ships_List[i].transform;
                    Ship_Controls.active_Ships_List[i].gameObject.AddComponent<Blip>();
                    for (int z = 0; z < Ship_Controls.active_Ships_List.Count; z++)
                    {
                        if((Ship_Controls.active_Ships_List[z].player_Controlled != true))
                        {
                            Ship_Controls.active_Ships_List[i].gameObject.GetComponent<Blip>().Target = Ship_Controls.active_Ships_List[z].gameObject.transform;
                        }

                    }

                }
                else
                {
                    Debug.Log("Generating 1 Enemy " + Ship_Controls.active_Ships_List[i].transform.position);
                    //Ship_Controls.active_Ships_List[i].gameObject.AddComponent<GenerateRadarObject>();
                    Ship_Controls.active_Ships_List[i].gameObject.AddComponent<Blip>();
                     for (int z = 0; z < Ship_Controls.active_Ships_List.Count; z++)
                    {
                        if((Ship_Controls.active_Ships_List[z].player_Controlled == true))
                        {
                            Ship_Controls.active_Ships_List[i].gameObject.GetComponent<Blip>().Target = Ship_Controls.active_Ships_List[z].gameObject.transform;
                        }

                    }
                    //RegisterRadarObject(Ship_Controls.active_Ships_List[i].gameObject, EnemyImage);
                }

            }
        }




    }

    void Update()
    {


        UpdatePlayers();
        


    }



}
