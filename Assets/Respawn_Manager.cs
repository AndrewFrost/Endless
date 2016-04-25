using UnityEngine;

public class Respawn_Manager : MonoBehaviour
{
	private static System.Collections.Generic.List<Respawn_Manager> respawn_Locations_List = new System.Collections.Generic.List<Respawn_Manager>();

	private int number_Of_Objects_In_Trigger = 0;

	void Start ()
	{
		Respawn_Manager.respawn_Locations_List.Add(this);
	}

	void OnTriggerEnter2D(Collider2D other)
	{
		this.number_Of_Objects_In_Trigger = this.number_Of_Objects_In_Trigger + 1;
	}

	void OnTriggerExit2D(Collider2D other)
	{
		this.number_Of_Objects_In_Trigger = this.number_Of_Objects_In_Trigger - 1;
	}

	void OnDestroy()
	{
		Respawn_Manager.respawn_Locations_List.Remove(this);
	}

	public static Vector3 find_Best_Respawn_Location()
	{
		System.Collections.Generic.List<Respawn_Manager> best_Respawn_Locations = new System.Collections.Generic.List<Respawn_Manager>();
		best_Respawn_Locations.Add(Respawn_Manager.respawn_Locations_List[0]);
		int lowest_Object_Count = Respawn_Manager.respawn_Locations_List[0].number_Of_Objects_In_Trigger;
		for(int i = 1; i < Respawn_Manager.respawn_Locations_List.Count; i++)
		{
			Debug.Log("Location " + i + " has " + Respawn_Manager.respawn_Locations_List[i].number_Of_Objects_In_Trigger + " objects inside.");
			if(Respawn_Manager.respawn_Locations_List[i].number_Of_Objects_In_Trigger <= lowest_Object_Count)
			{
				if(Respawn_Manager.respawn_Locations_List[i].number_Of_Objects_In_Trigger < lowest_Object_Count)
				{
					best_Respawn_Locations.Clear();
				}
				best_Respawn_Locations.Add(Respawn_Manager.respawn_Locations_List[i]);
			}
		}
		Debug.Log("There are " + best_Respawn_Locations.Count + " good respawn locations.");
		return best_Respawn_Locations[Random.Range(0, best_Respawn_Locations.Count)].transform.position;
	}
}
