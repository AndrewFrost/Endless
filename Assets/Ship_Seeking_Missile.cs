using UnityEngine;

public class Ship_Seeking_Missile : MonoBehaviour
{
	Transform ship_Transform_Locked_On = null;
	PhotonPlayer projectile_Owner;
	Rigidbody2D rigid_Body_2D;

	void Start()
	{
		this.projectile_Owner = this.GetComponentInParent<PhotonView>().owner;
		this.rigid_Body_2D = this.GetComponentInParent<Rigidbody2D>();
	}

	void FixedUpdate()
	{
		if(this.ship_Transform_Locked_On != null)
		{
			this.transform.parent.eulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2((this.ship_Transform_Locked_On.transform.position - this.transform.parent.position).y, (this.ship_Transform_Locked_On.transform.position - this.transform.parent.position).x) * Mathf.Rad2Deg - 90.0f);
			this.rigid_Body_2D.velocity = this.transform.parent.up * this.rigid_Body_2D.velocity.magnitude;
		}
	}

	void OnTriggerEnter2D(Collider2D other)
	{
		if(this.ship_Transform_Locked_On == null)
		{
			if(other.gameObject.tag == "Ship" && other.gameObject.GetComponentInParent<PhotonView>().owner != this.projectile_Owner)
			{
				this.ship_Transform_Locked_On = other.gameObject.transform;
			}
		}
	}
}
