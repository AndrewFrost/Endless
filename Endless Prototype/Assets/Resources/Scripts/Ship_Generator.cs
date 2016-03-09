using UnityEngine;

public class Ship_Generator : MonoBehaviour
{
	[HideInInspector]
	public string ship_To_Instantiate;
	[HideInInspector]
	public float time_To_Generate_Ship;
	[HideInInspector]
	public string owner;
	[HideInInspector]
	public Camera owner_Camera;

	private void Start ()
	{
	}

	private void FixedUpdate ()
	{
		if(Time.fixedTime > this.time_To_Generate_Ship)
		{
			GameObject new_Ship = (GameObject)Object.Instantiate(Resources.Load(this.ship_To_Instantiate), Ship_Controls.respawn_Location, Ship_Controls.zero_Quaternion);
			if(this.owner != "")
			{
				new_Ship.GetComponent<Ship_Controls>().player_Controlled = true;
				new_Ship.GetComponent<Ship_Controls>().player_Camera = owner_Camera;
				new_Ship.GetComponent<Health_Statistics>().owner = this.owner;
			}
			Object.Destroy(this.gameObject);
		}
	}
}
