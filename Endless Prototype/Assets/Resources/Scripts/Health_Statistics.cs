using UnityEngine;

public class Health_Statistics : MonoBehaviour
{
    [Header("Damage Modifiers")]
    public float shield_Damage_Resistance;
    public float hull_Damage_Resistance;
    private float projectile_Damage_Modifier;

	[Header("Health Settings")]
	public float maximum_Hull_Integrity;
	public float hull_Integrity;
	public float maximum_Shield_Strength;
	public float shield_Strength;
	public float shield_Regeneration_Rate;

	[Header("On-hit particle and sound effects")]
	public GameObject[] shield_Active_Effects;
	public GameObject[] on_Shield_Regenerating_Effects;
	public GameObject[] on_Shield_Reached_Max_Effects;
	public GameObject[] on_Shield_Hit_Effects;
	public GameObject[] on_Shield_Depleted_Effects;
	public GameObject[] on_Shield_Beginning_Regeneration_Effects;
	public GameObject[] on_Hull_Hit_Effects;
	public GameObject[] on_Hull_Minor_Damage_Effects;
	public GameObject[] on_Hull_Major_Damage_Effects;


	[Header("Other")]
	public string derived_From_Prefab;	//Temporarily being used for ship respawning- ensure the string stored here refers to a valid prefabricated object. A menu for selecting your next ship will be used instead.
	public bool respawn_On_Death;
	public float respawn_Delay;
	public string owner;

	[HideInInspector]
	public bool is_Alive = true;
//	[HideInInspector]
//	public float time_Of_Last_Death;

	private void FixedUpdate()
	{
		this.shield_Strength = Mathf.Min(this.shield_Strength + this.shield_Regeneration_Rate * Time.fixedDeltaTime, this.maximum_Shield_Strength);
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if(collision.gameObject.tag != "Bullet" && collision.gameObject.tag != "Laser" && collision.gameObject.tag != "Rocket")
		{
			float relative_Velocity_Magnitude = collision.relativeVelocity.magnitude;
			float inverse_Relative_Mass = 1.0f;		//Used to reduce damage on heavy objects, but is capped at 1 to avoid dealing extra damage to the lighter object. If no rigid body is present in either object, a value of 1 is used.

			if(collision.gameObject.GetComponentInParent<Rigidbody2D>() != null && this.gameObject.GetComponentInParent<Rigidbody2D>() != null)
			{
				inverse_Relative_Mass = Mathf.Min(collision.gameObject.GetComponentInParent<Rigidbody2D>().mass / this.gameObject.GetComponentInParent<Rigidbody2D>().mass, 1.0f);
			}

			if(this.shield_Strength < relative_Velocity_Magnitude * inverse_Relative_Mass)
			{
				this.hull_Integrity = this.hull_Integrity - relative_Velocity_Magnitude * inverse_Relative_Mass + this.shield_Strength;
				this.shield_Strength = 0;
				if(this.hull_Integrity <= 0)
				{
					if(this.is_Alive == true)
					{
						this.is_Alive = false;
						if(this.gameObject.GetComponentInChildren<Camera>() != null)
						{
							this.gameObject.GetComponentInChildren<Camera>().transform.parent = null;
						}
						/*GameObject dying_Ship = (GameObject)*/Object.Instantiate(Resources.Load("Explosion 1"), this.transform.position, this.transform.rotation);
						if(this.respawn_On_Death == true)
						{
							Ship_Generator ship_Generator = ((GameObject)Object.Instantiate(Resources.Load("Ship Generator"), Ship_Controls.zero_Vector3, Ship_Controls.zero_Quaternion)).GetComponent<Ship_Generator>();
							ship_Generator.ship_To_Instantiate = this.derived_From_Prefab;
							ship_Generator.time_To_Generate_Ship = Time.fixedTime + this.respawn_Delay;
							ship_Generator.owner = this.owner;
							ship_Generator.owner_Camera = this.GetComponent<Ship_Controls>().player_Camera;
						}
						Object.Destroy(this.gameObject);
					}
				}
			}
			else
			{
				this.shield_Strength = this.shield_Strength - relative_Velocity_Magnitude * inverse_Relative_Mass;
			}
		}
		else
		{
			Projectile projectile = collision.gameObject.GetComponent<Projectile>();

			if(projectile.tag == "Bullet" || this.shield_Strength < projectile.damage - projectile.damage * this.shield_Damage_Resistance)
			{
                float hull_Damage_Suffered;
                if (projectile.tag == "Bullet")
                {
                    hull_Damage_Suffered = projectile.damage;
                }
                else
                {
                    hull_Damage_Suffered = (projectile.damage - projectile.damage * this.shield_Damage_Resistance) - this.shield_Strength;
                }
                this.hull_Integrity = this.hull_Integrity - (hull_Damage_Suffered - hull_Damage_Suffered * hull_Damage_Resistance);
				this.shield_Strength = 0;
				if(this.hull_Integrity <= 0)
				{
					if(this.is_Alive == true)
					{
						this.is_Alive = false;
					//	this.time_Of_Last_Death = Time.fixedTime;
						if(collision.gameObject.GetComponentInChildren<Camera>() != null)
						{
							collision.gameObject.GetComponentInChildren<Camera>().transform.parent = null;
						}
						/*GameObject dying_Ship = (GameObject)*/Object.Instantiate(Resources.Load("Explosion"), collision.gameObject.transform.position, collision.gameObject.transform.rotation);
						if(this.respawn_On_Death == true)
						{
							Ship_Generator ship_Generator = ((GameObject)Object.Instantiate(Resources.Load("Ship Generator"), Ship_Controls.zero_Vector3, Ship_Controls.zero_Quaternion)).GetComponent<Ship_Generator>();
							ship_Generator.ship_To_Instantiate = this.derived_From_Prefab;
							ship_Generator.time_To_Generate_Ship = Time.fixedTime + this.respawn_Delay;
							ship_Generator.owner = this.owner;
							ship_Generator.owner_Camera = this.GetComponent<Ship_Controls>().player_Camera;
						}
						Object.Destroy(this.gameObject);
					}
				}
			}
			else
			{
                if(projectile.tag == "Plasma")
                {
                    this.projectile_Damage_Modifier = .25f;
                }
                else if(projectile.tag == "Explosive")
                {
                    this.projectile_Damage_Modifier = -.75f;
                }
				this.shield_Strength = this.shield_Strength - (projectile.damage - projectile.damage * this.shield_Damage_Resistance + projectile.damage * this.projectile_Damage_Modifier);
                this.projectile_Damage_Modifier = 0;
			}
		}
	}
}
