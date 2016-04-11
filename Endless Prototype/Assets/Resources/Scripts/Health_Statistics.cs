using UnityEngine;
using System.Collections;

public class Health_Statistics : MonoBehaviour
{
    [Header("Damage Modifiers")]
    public float hull_Damage_Resistance;

	[Header("Health Settings")]
	public float maximum_Hull_Integrity;
	public float hull_Integrity;

	[Header("On-hit particle and sound effects")]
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

    public Shield_Statistics shieldStats;

	private void OnCollisionEnter2D(Collision2D collision)
	{
        shieldStats = (Shield_Statistics)GetComponent("Shield_Statistics");
        shieldStats.regenActive = false;
        print("Shield Strength = " + shieldStats.shield_Strength);
        print("Hull Strength = " + this.hull_Integrity);

        if (shieldStats.shield_Strength == 0 || shieldStats == null)
        {
            if (collision.gameObject.tag != "Bullet" && collision.gameObject.tag != "Plasma" && collision.gameObject.tag != "Explosive")
            {
                float relative_Velocity_Magnitude = collision.relativeVelocity.magnitude;
                float inverse_Relative_Mass = 1.0f;     //Used to reduce damage on heavy objects, but is capped at 1 to avoid dealing extra damage to the lighter object. If no rigid body is present in either object, a value of 1 is used.

                if (collision.gameObject.GetComponentInParent<Rigidbody2D>() != null && this.gameObject.GetComponentInParent<Rigidbody2D>() != null)
                {
                    inverse_Relative_Mass = Mathf.Min(collision.gameObject.GetComponentInParent<Rigidbody2D>().mass / this.gameObject.GetComponentInParent<Rigidbody2D>().mass, 1.0f);
                }

                this.hull_Integrity = this.hull_Integrity - relative_Velocity_Magnitude * inverse_Relative_Mass;

                if (this.hull_Integrity <= 0)
                {
                    if (this.is_Alive == true)
                    {
                        this.is_Alive = false;
                        if (this.gameObject.GetComponentInChildren<Camera>() != null)
                        {
                            this.gameObject.GetComponentInChildren<Camera>().transform.parent = null;
                        }
                        /*GameObject dying_Ship = (GameObject)*/
                        Object.Instantiate(Resources.Load("Explosion 1"), this.transform.position, this.transform.rotation);
                        if (this.respawn_On_Death == true)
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
                Projectile projectile = collision.gameObject.GetComponent<Projectile>();

                float hull_Damage_Suffered;
                hull_Damage_Suffered = projectile.damage;
                this.hull_Integrity = this.hull_Integrity - (hull_Damage_Suffered - hull_Damage_Suffered * hull_Damage_Resistance);

                if(this.hull_Integrity <= 0)
                {
                    this.is_Alive = false;
                    //	this.time_Of_Last_Death = Time.fixedTime;
                    if (collision.gameObject.GetComponentInChildren<Camera>() != null)
                    {
                        collision.gameObject.GetComponentInChildren<Camera>().transform.parent = null;
                    }
                    /*GameObject dying_Ship = (GameObject)*/
                    Object.Instantiate(Resources.Load("Explosion"), collision.gameObject.transform.position, collision.gameObject.transform.rotation);
                    if (this.respawn_On_Death == true)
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
	}
}
