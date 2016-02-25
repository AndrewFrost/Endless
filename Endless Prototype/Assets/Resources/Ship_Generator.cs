using UnityEngine;

public class Ship_Generator : MonoBehaviour {

	[HideInInspector]
	public string ship_To_Instantiate;

	private float time_To_Generate_Ship;

	void Start ()
	{
		this.time_To_Generate_Ship = Time.fixedTime + 5.0f;
	}
	
	void FixedUpdate () {
		if(Time.fixedTime > this.time_To_Generate_Ship)
		{
			Object.Instantiate(Resources.Load(this.ship_To_Instantiate), Ship_Controls.zero_Vector3, Ship_Controls.zero_Quaternion);
			Object.Destroy(this.gameObject);
		}
	}
}
