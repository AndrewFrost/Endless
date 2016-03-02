using UnityEngine;

public class Gravity : MonoBehaviour
{
	public float mass;

	public static System.Collections.Generic.List<Rigidbody2D> affected_Rigid_Bodies_List;

	static Gravity()
	{
		affected_Rigid_Bodies_List = new System.Collections.Generic.List<Rigidbody2D>();
	}

//	public void OnValidate()
//	{
//		affected_Rigid_Bodies_List = new System.Collections.Generic.List<Rigidbody2D>();
//	}

	void FixedUpdate()
	{

		for(int i = 0; i < affected_Rigid_Bodies_List.Count; i++)
		{
			if(affected_Rigid_Bodies_List[i] != null)
			{
				affected_Rigid_Bodies_List[i].AddForce((0.00000000006674f * ((this.mass * affected_Rigid_Bodies_List[i].mass) / (this.gameObject.transform.position - affected_Rigid_Bodies_List[i].gameObject.transform.position).sqrMagnitude)) *  (this.gameObject.transform.position - affected_Rigid_Bodies_List[i].gameObject.transform.position).normalized);
			}
			else
			{
				affected_Rigid_Bodies_List.RemoveAt(i);
			}
		}
	}
}
