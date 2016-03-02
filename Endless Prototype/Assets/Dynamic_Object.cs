using UnityEngine;
using System.Collections;

public class Dynamic_Object : MonoBehaviour
{
	public Vector2 initial_Velocity;
	void Start ()
	{
		Gravity.affected_Rigid_Bodies_List.Add(this.gameObject.GetComponent<Rigidbody2D>());
		this.gameObject.GetComponent<Rigidbody2D>().velocity = initial_Velocity;
	}
}
