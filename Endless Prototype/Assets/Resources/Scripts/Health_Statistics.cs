using UnityEngine;

public class Health_Statistics : MonoBehaviour
{
	[Header("Health Settings")]
	public float maximum_Hull_Integrity;
	public float hull_Integrity;
	public float maximum_Shield_Strength;
	public float shield_Strength;
	public float shield_Regeneration_Rate;

	[Header("On-hit particle and sound effects")]
	public GameObject[] on_Shield_Hit_Effects;
	public GameObject[] on_Hull_Hit_Effects;

	[Header("Other")]
	public string derived_From_Prefab;	//Temporarily being used for ship respawning- ensure the string stored here refers to a valid prefabricated object. A menu for selecting your next ship will be used instead.
	public bool respawn_On_Death;
	public float respawn_Delay;
	public string owner;

	[HideInInspector]
	public bool is_Alive = true;
//	[HideInInspector]
//	public float time_Of_Last_Death;
}
