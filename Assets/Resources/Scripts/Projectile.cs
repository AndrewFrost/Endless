using UnityEngine;

public class Projectile : MonoBehaviour
{
	[HideInInspector]
	public float duration;
	[HideInInspector]
	public float damage;

	private void Start()
	{
		Gravity.affected_Rigid_Bodies_List.Add(this.gameObject.GetComponent<Rigidbody2D>());
		this.Invoke("destroy", this.duration);
//		Object.Destroy(this.gameObject, this.duration);
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
/*		if(collision.gameObject.tag == "Ship")
		{
			Health_Statistics ship = collision.gameObject.GetComponent<Health_Statistics>();
			if(ship.shield_Strength < this.damage)
			{
				ship.hull_Integrity = ship.hull_Integrity - this.damage + ship.shield_Strength;
				ship.shield_Strength = 0;
				if(ship.hull_Integrity <= 0)
				{
					if(ship.is_Alive == true)
					{
						ship.is_Alive = false;
					//	ship.time_Of_Last_Death = Time.fixedTime;
						if(collision.gameObject.GetComponentInChildren<Camera>() != null)
						{
							collision.gameObject.GetComponentInChildren<Camera>().transform.parent = null;
						}
						/*GameObject dying_Ship = (GameObject)*//*Object.Instantiate(Resources.Load("Explosion"), collision.gameObject.transform.position, collision.gameObject.transform.rotation);
						if(ship.respawn_On_Death == true)
						{
							Ship_Generator ship_Generator = ((GameObject)Object.Instantiate(Resources.Load("Ship Generator"), Ship_Controls.zero_Vector3, Ship_Controls.zero_Quaternion)).GetComponent<Ship_Generator>();
							ship_Generator.ship_To_Instantiate = ship.derived_From_Prefab;
							ship_Generator.time_To_Generate_Ship = Time.fixedTime + ship.respawn_Delay;
							ship_Generator.owner = ship.owner;
							
						}
						Object.Destroy(collision.gameObject);
					}
				}
			}
			else
			{
				ship.shield_Strength = ship.shield_Strength - this.damage;
			}
		}*/
		GameObject audio_Container = new GameObject();
		AudioSource original_Audio_Source_Properties = this.GetComponent<AudioSource>();
		AudioSource temporary_Audio_Source_Properties = audio_Container.AddComponent<AudioSource>();
		temporary_Audio_Source_Properties.clip = original_Audio_Source_Properties.clip;
		temporary_Audio_Source_Properties.volume = original_Audio_Source_Properties.volume;
		temporary_Audio_Source_Properties.pitch = original_Audio_Source_Properties.pitch;
		temporary_Audio_Source_Properties.spatialBlend = original_Audio_Source_Properties.spatialBlend;
		temporary_Audio_Source_Properties.maxDistance = original_Audio_Source_Properties.maxDistance;
		temporary_Audio_Source_Properties.rolloffMode = original_Audio_Source_Properties.rolloffMode;
		temporary_Audio_Source_Properties.Play();
		Object.Destroy(audio_Container, temporary_Audio_Source_Properties.clip.length);
		PhotonNetwork.Destroy(this.gameObject);
	}

	private void destroy()
	{
		PhotonNetwork.Destroy(this.gameObject);
	}
}
